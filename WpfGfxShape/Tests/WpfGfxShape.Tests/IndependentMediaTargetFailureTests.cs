using System.Reflection;
using System.Runtime.InteropServices;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

public sealed partial class MediaFoundationResourceTests
{
    /// <summary>Verifies that a failed URL copy clears metadata and permits resubmission without replacing the open operation.</summary>
    [TestMethod]
    [DoNotParallelize]
    public async Task WhenReplacementUrlAllocationFailsThenMetadataClearsAndOldUrlResubmitsAsync()
    {
        const int heapLimit = 32 * 1024 * 1024;
        long available = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
        if (!OperatingSystem.IsWindows() || available != heapLimit)
        {
            Assert.Inconclusive($"Requires Windows and an effective 32 MiB GC budget; reported {available} bytes.");
        }

        string root = Path.Combine(AppContext.BaseDirectory, "Results", "open-url-oom-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string input = Path.Combine(root, "source.avi");
        WriteSourceReaderAvi(input);
        IndependentMediaIdentity media = IndependentMediaIdentity.Create();
        TimeSpan timeout = TimeSpan.FromSeconds(15);
        try
        {
            Assert.AreEqual(0, IdentityOpen(media.Pointer, input));
            Task originalOperation = media.Completion;
            await originalOperation.WaitAsync(timeout);
            Assert.AreEqual(IndependentMediaState.Opened, media.State);
            Assert.AreEqual((0, 2u, 0, 1u, 0, 40000000L), ReadOpenMetadata(media.Pointer));

            int replacementHr = OpenOversizedUrl(media.Pointer);
            bool operationUnchanged = ReferenceEquals(originalOperation, media.Completion);
            var metadataAfterFailure = ReadOpenMetadata(media.Pointer);
            int retryHr = IdentityOpen(media.Pointer, input);
            Task retryOperation = media.Completion;

            Assert.AreEqual((unchecked((int)0x8007000E), true, (0, 0u, 0, 0u, 0, 0L), 0, true),
                (replacementHr, operationUnchanged, metadataAfterFailure, retryHr, !ReferenceEquals(originalOperation, retryOperation)),
                "Expected synchronous E_OUTOFMEMORY, unchanged operation, S_OK/zero width, height and length, then a new operation for the old URL.");
            await retryOperation.WaitAsync(timeout);
            Assert.AreEqual((0, 2u, 0, 1u, 0, 40000000L), ReadOpenMetadata(media.Pointer));
        }
        finally
        {
            IdentityCall(media.Pointer, 5);
            try { await media.Completion.WaitAsync(timeout); }
            finally { IdentityRef(media.Pointer, 2); }
        }
    }

    private static unsafe int OpenOversizedUrl(nint self)
    {
        // One UTF-16 copy alone exceeds the GC limit; the input itself is not on the managed heap.
        const int charCount = 40 * 1024 * 1024 / sizeof(char);
        char* url = (char*)NativeMemory.Alloc((nuint)(charCount + 1), (nuint)sizeof(char));
        try
        {
            new Span<char>(url, charCount).Fill('x');
            url[charCount] = '\0';
            return ((delegate* unmanaged[Stdcall]<nint, char*, int>)(*(nint**)self)[3])(self, url);
        }
        finally { NativeMemory.Free(url); }
    }

    private static unsafe (int WidthHr, uint Width, int HeightHr, uint Height, int LengthHr, long Length) ReadOpenMetadata(nint self)
    {
        nint* table = *(nint**)self;
        uint width = uint.MaxValue, height = uint.MaxValue;
        long length = -1;
        int widthHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[19])(self, &width);
        int heightHr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)table[18])(self, &height);
        int lengthHr = ((delegate* unmanaged[Stdcall]<nint, long*, int>)table[20])(self, &length);
        return (widthHr, width, heightHr, height, lengthHr, length);
    }

    /// <summary>Preserves asynchronous failure when WPF submits initialization targets in either order.</summary>
    [DataTestMethod]
    [DataRow(false, 0d)]
    [DataRow(false, 1d)]
    [DataRow(true, 0d)]
    [DataRow(true, 1d)]
    public async Task WhenOpenFailureCrossesTargetUpdatesThenOriginalFailureIsRaisedOnceAsync(bool failureFirst, double rate)
    {
        var media = IndependentMediaIdentity.Create();
        var events = new ControlEvents(media);
        nint proxy = CreateControlProxy(events);
        object gate = typeof(IndependentMediaIdentity).GetField("_gate", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(media)!;
        try
        {
            Assert.AreEqual(0, media.AttachEvents(proxy));
            ReleaseControlProxy(proxy);
            proxy = 0;
            // Holding the production admission lock prevents failure completion from overtaking targets.
            lock (gate)
            {
                Assert.AreEqual(0, IdentityOpen(media.Pointer, " "));
                if (!failureFirst)
                {
                    Assert.AreEqual(0, IdentitySeek(media.Pointer, 0));
                    Assert.AreEqual(0, IdentityRate(media.Pointer, rate));
                }
            }
            await media.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            if (failureFirst)
            {
                Assert.AreEqual(0, IdentitySeek(media.Pointer, 0));
                Assert.AreEqual(0, IdentityRate(media.Pointer, rate));
            }
            int failure = await events.Failed.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.AreEqual((unchecked((int)0x80070057), unchecked((int)0x80070057), IndependentMediaState.Failed, 1),
                (failure, media.Failure, media.State, events.Kinds.Count(kind => kind == 8)));
            Assert.AreEqual(unchecked((int)0x80070057), IdentitySeek(media.Pointer, -1));
            Assert.AreEqual(0, IdentityRate(media.Pointer, 2));
            var previous = media.Owner;
            IdentityCall(media.Pointer, 5);
            await media.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.AreEqual(0, IdentityOpen(media.Pointer, " "));
            await media.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.AreEqual((false, true, IndependentMediaState.Failed, unchecked((int)0x80070057)),
                (ReferenceEquals(previous, media.Owner), previous!.ThreadExited, media.State, media.Failure));
        }
        finally
        {
            if (proxy != 0) ReleaseControlProxy(proxy);
            IdentityCall(media.Pointer, 5);
            await media.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            IdentityRef(media.Pointer, 2);
        }
    }
}
