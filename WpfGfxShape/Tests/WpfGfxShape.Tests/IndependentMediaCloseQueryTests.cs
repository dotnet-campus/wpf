using System.Reflection;
using WpfGfxShape.Core.Av;

namespace WpfGfxShape.Tests;

[TestClass]
public sealed unsafe class IndependentMediaCloseQueryTests
{
    /// <summary>Checks the six sourcecase COM getters before and after cleanup, including repeated Close.</summary>
    [DataTestMethod]
    [DataRow(6)]
    [DataRow(16)]
    [DataRow(17)]
    [DataRow(18)]
    [DataRow(19)]
    [DataRow(20)]
    public void WhenSourceIsClosedThenQueriesSucceedThroughRepeatedClose(int slot)
    {
        var media = IndependentMediaIdentity.Create();
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(self));
            var immediate = Read(self, table, slot);
            media.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            var completed = Read(self, table, slot);
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(self));
            Assert.AreEqual(((0, 0L), (0, 0L), (0, 0L)), (immediate, completed, Read(self, table, slot)));
            Assert.AreEqual(slot is 16 or 17 ? unchecked((int)0x80070057) : unchecked((int)0x80004003),
                ((delegate* unmanaged[Stdcall]<nint, void*, int>)table[slot])(self, null));
        }
        finally { ((delegate* unmanaged[Stdcall]<nint, uint>)table[2])(self); }
        Assert.AreEqual((unchecked((int)0x80000013), 0L), Read(self, table, slot));
    }

    /// <summary>Reflection assembles known metadata; this is not a real Native asynchronous interleaving.</summary>
    [DataTestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void WhenSourceClosesThenPresenceCacheSurvivesStaleOwnerPublication(bool audio, bool video)
    {
        var media = IndependentMediaIdentity.Create();
        var owner = new IndependentVideoPlaybackOwner();
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            typeof(IndependentMediaIdentity).GetField("_owner", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(media, owner);
            Set(media, "State", IndependentMediaState.Opened);
            Set(owner, "HasAudio", (bool?)audio);
            Set(owner, "Width", video ? 2u : 0u);
            Set(owner, "Height", video ? 1u : 0u);
            Set(owner, "Duration100ns", (long?)10000000);
            typeof(IndependentVideoPlaybackOwner).GetField("_presenterDisplaySize", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(owner, video ? (2UL << 32) | 1UL : 0UL);
            typeof(IndependentMediaIdentity).GetMethod("PublishMetadata", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(media, [owner]);
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(self));
            var immediate = (Read(self, table, 17), Read(self, table, 16));
            Set(owner, "HasAudio", (bool?)!audio);
            Set(owner, "Width", video ? 0u : 2u);
            Set(owner, "Height", video ? 0u : 1u);
            typeof(IndependentVideoPlaybackOwner).GetField("_presenterDisplaySize", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(owner, video ? 0UL : (2UL << 32) | 1UL);
            typeof(IndependentMediaIdentity).GetMethod("PublishMetadata", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(media, [owner]);
            media.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            var expected = ((0, audio ? 1L : 0L), (0, video ? 1L : 0L));
            Assert.AreEqual((expected, expected, (0, 0L), (0, 0L), (0, 0L), (0, 0L)),
                (immediate, (Read(self, table, 17), Read(self, table, 16)), Read(self, table, 19),
                    Read(self, table, 18), Read(self, table, 20), Read(self, table, 6)));
        }
        finally { ((delegate* unmanaged[Stdcall]<nint, uint>)table[2])(self); }
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenSameUrlIsSubmittedThenSlot3DoesNotAllocate(bool trailingData)
    {
        var media = IndependentMediaIdentity.Create();
        string source = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.mp4");
        string repeated = trailingData ? source + "\0ignored" : source;
        try
        {
            Assert.AreEqual(0, Open(media, source));
            media.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
            Task operation = media.Completion;
            for (int i = 0; i < 64; i++) Open(media, repeated);

            int result = 0;
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 64; i++) result |= Open(media, repeated);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.AreEqual((0, 0L, operation), (result, allocated, media.Completion));
        }
        finally { CloseAndRelease(media); }
    }

    [TestMethod]
    public void WhenUrlDiffersOnlyInCaseThenSlot3SubmitsAnotherOpen()
    {
        var media = IndependentMediaIdentity.Create();
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            Assert.AreEqual(0, Open(media, Path.Combine(directory, "missing.mp4")));
            Task first = media.Completion;

            int result = Open(media, Path.Combine(directory, "Missing.mp4"));

            Assert.AreEqual((0, false), (result, ReferenceEquals(first, media.Completion)));
        }
        finally { CloseAndRelease(media); }
    }

    [TestMethod]
    public void WhenNullAndEmptyUrlsAlternateThenSlot3TreatsThemAsDistinct()
    {
        var media = IndependentMediaIdentity.Create();
        try
        {
            Task initial = media.Completion;
            int empty = Open(media, string.Empty);
            Task opening = media.Completion;
            int clear = Open(media, null);

            Assert.AreEqual((0, false, 0, false),
                (empty, ReferenceEquals(initial, opening), clear, ReferenceEquals(opening, media.Completion)));
        }
        finally { CloseAndRelease(media); }
    }

    [TestMethod]
    public void WhenClosedThenOpeningNullDoesNotSubmitAnotherOperation()
    {
        var media = IndependentMediaIdentity.Create();
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            string source = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.mp4");
            Assert.AreEqual(0, Open(media, source));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(self));
            var closed = (media.Completion, media.UiFrameGeneration, media.State);

            int result = Open(media, null);

            Assert.AreEqual((0, closed), (result, (media.Completion, media.UiFrameGeneration, media.State)));
        }
        finally { CloseAndRelease(media); }
    }

    [DataTestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenClosedThenSubsequentOpenIsAcceptedAndSameSourceIsNoOp(bool empty)
    {
        var media = IndependentMediaIdentity.Create();
        string source = empty ? string.Empty : Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "missing.mp4");
        try
        {
            Assert.AreEqual(0, Open(media, source));
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)media.Pointer)[5])(media.Pointer));
            object gate = typeof(IndependentMediaIdentity).GetField("_gate", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(media)!;
            lock (gate)
            {
                Task closed = media.Completion;
                int reopened = Open(media, source);
                Task operation = media.Completion;
                int same = Open(media, source);
                Assert.AreEqual((0, false, 0, IndependentMediaState.Opening, operation),
                    (reopened, ReferenceEquals(closed, operation), same, media.State, media.Completion));
            }
        }
        finally { CloseAndRelease(media); }
    }

    [TestMethod]
    public void WhenShutDownThenOpeningNullRemainsRejected()
    {
        var media = IndependentMediaIdentity.Create();
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[22])(self));
            Task shutdown = media.Completion;

            int result = Open(media, null);

            Assert.AreEqual((unchecked((int)0x80000013), shutdown), (result, media.Completion));
        }
        finally { CloseAndRelease(media); }
    }

    private static int Open(IndependentMediaIdentity media, string? source)
    {
        nint self = media.Pointer;
        fixed (char* path = source)
            return ((delegate* unmanaged[Stdcall]<nint, char*, int>)(*(nint**)self)[3])(self, path);
    }

    private static void CloseAndRelease(IndependentMediaIdentity media)
    {
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(self);
            media.Completion.WaitAsync(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
        }
        finally { ((delegate* unmanaged[Stdcall]<nint, uint>)table[2])(self); }
    }

    /// <summary>Terminal shutdown still rejects every sourcecase getter.</summary>
    [DataTestMethod]
    [DataRow(6)]
    [DataRow(16)]
    [DataRow(17)]
    [DataRow(18)]
    [DataRow(19)]
    [DataRow(20)]
    public void WhenTerminalThenQueriesRemainInvalid(int slot)
    {
        var media = IndependentMediaIdentity.Create();
        nint self = media.Pointer;
        nint* table = *(nint**)self;
        try
        {
            ((delegate* unmanaged[Stdcall]<nint, int>)table[22])(self);
            Assert.AreEqual((unchecked((int)0x80000013), 0L), Read(self, table, slot));
        }
        finally { ((delegate* unmanaged[Stdcall]<nint, uint>)table[2])(self); }
    }

    private static (int Hr, long Value) Read(nint self, nint* table, int slot)
    {
        // All ABI output types fit here; use each real signature, not a widened output pointer.
        return slot switch
        {
            16 or 17 => ReadBoolean(self, table[slot]),
            18 or 19 => ReadDimension(self, table[slot]),
            _ => ReadTicks(self, table[slot])
        };
    }

    private static (int, long) ReadBoolean(nint self, nint method)
    {
        byte value = 9;
        int hr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)method)(self, &value);
        return (hr, value);
    }

    private static (int, long) ReadDimension(nint self, nint method)
    {
        uint value = 9;
        int hr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)method)(self, &value);
        return (hr, value);
    }

    private static (int, long) ReadTicks(nint self, nint method)
    {
        long value = 9;
        int hr = ((delegate* unmanaged[Stdcall]<nint, long*, int>)method)(self, &value);
        return (hr, value);
    }

    private static void Set(object target, string name, object? value)
        => target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.SetValue(target, value);
}
