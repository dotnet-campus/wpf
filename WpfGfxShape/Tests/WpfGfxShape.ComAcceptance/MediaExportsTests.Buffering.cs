using System.Diagnostics;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenLocalVideoIsPlayingOrClosedThenBufferingIsFalse(bool candidate)
    {
        string path = Path.Combine(AcceptancePaths.Results, $"buffering-local-{Guid.NewGuid():N}.avi");
        WriteSolidVideo(path);
        using var player = new SystemMedia(candidate ? LoadCandidate() : System.Runtime.InteropServices.NativeLibrary.Load(AcceptancePaths.OriginalDll), 1, useFactorySlot: true);
        nint media = player.Media;
        void** table = *(void***)media;
        (int Hr, byte Value) ReadBuffering()
        {
            byte value = 0xcc;
            int hr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)table[12])(media, &value);
            return (hr, value);
        }

        var initial = ReadBuffering();
        fixed (char* name = path)
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, char*, int>)table[3])(media, name));
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, double, int>)table[8])(media, 1));
        var elapsed = Stopwatch.StartNew();
        long position = 0;
        do
        {
            Assert.IsFalse(player.Events.Any(e => e.StartsWith("type=8;", StringComparison.Ordinal)), string.Join(" | ", player.Events));
            _ = ((delegate* unmanaged[Stdcall]<nint, long*, int>)table[6])(media, &position);
            if (position >= 2_000_000) break;
            player.WaitForNotification(TimeSpan.FromMilliseconds(25));
        } while (elapsed.Elapsed < TimeSpan.FromSeconds(10));
        Assert.IsTrue(position >= 2_000_000, "The media clock must advance before observing playback.");
        Assert.IsTrue(player.Events.Any(e => e.StartsWith("type=11;", StringComparison.Ordinal)), "Expected preroll before taking the playback observation.");
        var playing = ReadBuffering();
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(media));
        var closed = ReadBuffering();
        (int Hr, byte Value) shutdown;
        try
        {
            Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)table[22])(media));
            shutdown = ReadBuffering();
        }
        finally { player.ReleaseCallerReference(); }
        TestContext.WriteLine($"candidate={candidate}; position={position}; initial={initial}; playing={playing}; closed={closed}; shutdown={shutdown}");
        var notBuffering = (0, (byte)0);
        Assert.AreEqual((notBuffering, notBuffering, notBuffering, notBuffering), (initial, playing, closed, shutdown));
    }
}
