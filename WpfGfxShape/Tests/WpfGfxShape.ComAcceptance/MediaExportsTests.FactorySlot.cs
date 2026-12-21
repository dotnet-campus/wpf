using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    [TestMethod]
    [DataRow((byte)0, false)]
    [DataRow((byte)1, false)]
    [DataRow((byte)0, true)]
    [DataRow((byte)1, true)]
    public void WhenCallingPublishedFactorySlot7ThenCreationMatchesOriginal(byte canOpen, bool rejectProxy)
    {
        string originalPath = AcceptancePaths.OriginalDll;
        string candidatePath = AcceptancePaths.AotDll;
        using var originalFile = File.OpenRead(originalPath);
        string originalHash = AcceptancePaths.ValidateIdentity(originalFile, null);
        string candidateHash = AcceptancePaths.ValidateIdentity();
        Assert.AreNotEqual(originalHash, candidateHash);
        nint candidate = LoadCandidate();
        nint original = OriginalModule.Value;
        int apartment = CoInitializeEx(0, 2);
        try
        {
            Assert.IsTrue(apartment >= 0 || apartment == unchecked((int)0x80010106));
            Assert.AreNotEqual(original, candidate);
            using var process = Process.GetCurrentProcess();
            var modules = process.Modules.Cast<ProcessModule>().ToArray();
            string loadedOriginal = modules.Single(module => module.BaseAddress == original).FileName;
            string loadedCandidate = modules.Single(module => module.BaseAddress == candidate).FileName;
            Assert.IsTrue(string.Equals(originalPath, loadedOriginal, StringComparison.OrdinalIgnoreCase), loadedOriginal);
            Assert.IsTrue(string.Equals(candidatePath, loadedCandidate, StringComparison.OrdinalIgnoreCase), loadedCandidate);
            TestContext.WriteLine($"{RuntimeInformation.ProcessArchitecture}; original={loadedOriginal}; SHA256={originalHash}; candidate={loadedCandidate}; SHA256={candidateHash}");

            var expected = ObserveSlot7(original, canOpen, rejectProxy);
            var actual = ObserveSlot7(candidate, canOpen, rejectProxy);
            TestContext.WriteLine($"canOpen={canOpen}; rejectProxy={rejectProxy}; original={expected}; candidate={actual}");
            Assert.AreEqual(rejectProxy ? (unchecked((int)0x80004002), false, true) : (0, true, false), expected);
            Assert.AreEqual(expected, actual);
        }
        finally
        {
            if (apartment >= 0) CoUninitialize();
        }
    }

    private static (int Result, bool Published, bool Preserved) ObserveSlot7(nint module, byte canOpen, bool rejectProxy)
    {
        var createFactory = (delegate* unmanaged[Stdcall]<nint*, uint, int>)NativeLibrary.GetExport(module, "MILCreateFactory");
        var createProxy = (delegate* unmanaged[Stdcall]<FactoryContractDescriptor*, nint*, int>)NativeLibrary.GetExport(module, "MILCreateEventProxy");
        nint factory = 0, proxy = 0, media = 0;
        int disposals = 0;
        FactoryContractDispose dispose = _ => Interlocked.Increment(ref disposals);
        FactoryContractRaise raise = (_, _, _) => 0;
        try
        {
            Assert.AreEqual(0, createFactory(&factory, 0x200184C0));
            Assert.AreNotEqual(nint.Zero, factory);
            FactoryContractDescriptor descriptor = new() { Dispose = Marshal.GetFunctionPointerForDelegate(dispose), Raise = Marshal.GetFunctionPointerForDelegate(raise) };
            Assert.AreEqual(0, createProxy(&descriptor, &proxy));
            Assert.AreNotEqual(nint.Zero, proxy);
            var slot = (delegate* unmanaged[Stdcall]<nint, nint, byte, nint*, int>)(*(void***)factory)[7];
            nint output = -1;
            int result = slot(factory, rejectProxy ? factory : proxy, canOpen, &output);
            bool published = output != 0 && output != -1;
            if (result >= 0 && published)
            {
                media = output;
                Release(proxy);
                proxy = 0;
                Assert.AreEqual(0, Volatile.Read(ref disposals));
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)media)[5])(media));
                Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)media)[22])(media));
                uint remaining = ((delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)media)[2])(media);
                media = 0;
                Assert.AreEqual(0u, remaining, "The caller must receive exactly one media reference.");
            }
            else
            {
                var release = (delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)factory)[2];
                var addRef = (delegate* unmanaged[Stdcall]<nint, uint>)(*(void***)factory)[1];
                Assert.AreEqual(2u, addRef(factory));
                Assert.AreEqual(1u, release(factory));
                Release(proxy);
                proxy = 0;
            }
            Assert.IsTrue(SpinWait.SpinUntil(() => Volatile.Read(ref disposals) == 1, TimeSpan.FromSeconds(5)), "Proxy descriptor was not released exactly once.");
            return (result, published, output == -1);
        }
        finally
        {
            if (media != 0) _ = ((delegate* unmanaged[Stdcall]<nint, int>)(*(void***)media)[22])(media);
            Release(media);
            Release(proxy);
            Release(factory);
            GC.KeepAlive(raise);
            GC.KeepAlive(dispose);
        }
    }
}
