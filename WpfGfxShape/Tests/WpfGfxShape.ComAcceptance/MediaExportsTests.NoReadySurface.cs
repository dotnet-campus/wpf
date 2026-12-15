using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    private const long NoReadyLast = 123456789;
    private const uint NoReadyRed = 0x00ff0000;

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenOriginalMediaIsPrerolledThenObserveSurfaceWithoutPlayback(bool pcm)
    {
        string fixture = CreateNoReadyFixture(pcm);
        _ = ObserveNoReadySurface(fixture, pcm, candidate: false);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenMediaIsPrerolledThenCandidateSurfaceMatchesOriginal(bool pcm)
    {
        string fixture = CreateNoReadyFixture(pcm);
        var original = ObserveNoReadySurface(fixture, pcm, candidate: false);
        var candidate = ObserveNoReadySurface(fixture, pcm, candidate: true);
        Assert.AreNotEqual(original.Sha, candidate.Sha);
        Assert.AreEqual(original.Pass, candidate.Pass, "Pre-play surface observation; not a probe of internal WGX HRESULTs.");
    }

    private static string CreateNoReadyFixture(bool pcm)
    {
        if (pcm) return CreatePcmInput();
        string path = Path.Combine(AcceptancePaths.Results, $"m01-0032-{Guid.NewGuid():N}.avi");
        WriteSolidVideo(path, NoReadyRed);
        return path;
    }

    private (string Sha, NoReadySurfacePass Pass) ObserveNoReadySurface(string fixture, bool pcm, bool candidate)
    {
        string dll = candidate ? AcceptancePaths.AotDll : Path.Combine(AppContext.BaseDirectory, "inputs", "original", "wpfgfx_cor3.dll");
        string sha;
        using (FileStream binary = File.OpenRead(dll))
            sha = AcceptancePaths.ValidateIdentity(binary, expectedSha: null);
        nint module = NativeLibrary.Load(dll);
        using var player = new SystemMedia(module, 1);
        nint media = player.Media;
        var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)NativeLibrary.GetExport(module, "MILMediaOpen");
        var hasVideo = (delegate* unmanaged[Stdcall]<nint, byte*, int>)NativeLibrary.GetExport(module, "MILMediaHasVideo");
        var rate = (delegate* unmanaged[Stdcall]<nint, double, int>)NativeLibrary.GetExport(module, "MILMediaSetRate");
        string label = $"M01-0032 {(candidate ? "candidate" : "original")} {(pcm ? "PCM" : "AVI")}";
        TestContext.WriteLine($"{label}: {dll}; SHA256={sha}; fixture={fixture}; architecture={IntPtr.Size * 8}");

        fixed (char* name = fixture) Assert.AreEqual(0, open(media, name), "MILMediaOpen");
        Stopwatch timer = Stopwatch.StartNew();
        string[] events;
        while (true)
        {
            events = player.Events.ToArray();
            if (events.Any(e => e.StartsWith("type=11;", StringComparison.Ordinal) || e.StartsWith("type=8;", StringComparison.Ordinal))) break;
            TimeSpan remaining = TimeSpan.FromSeconds(15) - timer.Elapsed;
            if (remaining <= TimeSpan.Zero) break;
            player.WaitForNotification(remaining);
        }
        string packets = string.Join(" | ", events);
        Assert.IsTrue(events.Any(e => e.StartsWith("type=1;", StringComparison.Ordinal)) &&
            events.Any(e => e.StartsWith("type=11;", StringComparison.Ordinal)) &&
            !events.Any(e => e.StartsWith("type=8;", StringComparison.Ordinal)), packets);
        byte video = 0xcc;
        Assert.AreEqual(0, hasVideo(media, &video));
        Assert.AreEqual(pcm ? (byte)0 : (byte)1, video);

        nint provider = QuerySurfaceInterface(media, SurfaceProviderId), renderer = 0;
        try
        {
            renderer = GetSurfaceRenderer(provider);
            NoReadySurfacePass pass = ProbeNoReadySurface(renderer, NoReadyLast);
            TestContext.WriteLine($"{label}: {JsonSerializer.Serialize(pass)}; events={packets}");
            Assert.AreEqual((0, 0, 0, 0), (pass.Composition, pass.Render, pass.EndRender, pass.EndComposition));
            Assert.IsTrue(pass.HasBitmap);
            if (pcm) return (sha, pass);

            Assert.AreEqual(0, rate(media, 1), "MILMediaSetRate");
            timer.Restart();
            NoReadySurfacePass played;
            do
            {
                player.WaitForNotification(TimeSpan.FromMilliseconds(20));
                played = ProbeNoReadySurface(renderer, NoReadyLast);
                if (played is { Ready: 1, Width: 2, Height: 1, First: NoReadyRed, Second: NoReadyRed }) break;
            } while (timer.Elapsed < TimeSpan.FromSeconds(15));
            TestContext.WriteLine($"{label} after Play: {JsonSerializer.Serialize(played)}");
            Assert.AreEqual((0, 0, 0, 0, 1, 2u, 1u, (uint?)NoReadyRed, (uint?)NoReadyRed),
                (played.Composition, played.Render, played.EndRender, played.EndComposition, played.Ready, played.Width, played.Height, played.First, played.Second));
            Assert.AreNotEqual(NoReadyLast, played.Last);
            return (sha, pass);
        }
        finally
        {
            Release(renderer);
            Release(provider);
        }
    }

    private static NoReadySurfacePass ProbeNoReadySurface(nint renderer, long last)
    {
        void** table = *(void***)renderer;
        int ready = -1, render = int.MinValue, endRender = int.MinValue, endComposition = int.MinValue;
        uint width = 0, height = 0;
        uint? first = null, second = null;
        int format = 0;
        nint bitmap = 0;
        int composition = ((delegate* unmanaged[Stdcall]<nint, nint, int, int, long*, int*, int>)table[3])(renderer, 0, 0, 1, &last, &ready);
        if (composition >= 0)
        {
            try
            {
                render = ((delegate* unmanaged[Stdcall]<nint, nint, nint*, int>)table[4])(renderer, 0, &bitmap);
                if (render >= 0 && bitmap != 0)
                {
                    void** source = *(void***)bitmap;
                    Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, uint*, uint*, int>)source[3])(bitmap, &width, &height));
                    Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int*, int>)source[4])(bitmap, &format));
                    if (width >= 2 && height >= 1)
                    {
                        SurfaceRect area = new() { Width = 2, Height = 1 };
                        uint* pixels = stackalloc uint[2] { uint.MaxValue, uint.MaxValue };
                        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, SurfaceRect*, uint, uint, byte*, int>)source[7])(bitmap, &area, 8, 8, (byte*)pixels));
                        first = pixels[0] & 0x00ffffff;
                        second = pixels[1] & 0x00ffffff;
                    }
                }
            }
            finally
            {
                if (render >= 0) endRender = ((delegate* unmanaged[Stdcall]<nint, int>)table[5])(renderer);
                endComposition = ((delegate* unmanaged[Stdcall]<nint, nint, int>)table[6])(renderer, 0);
                Release(bitmap);
            }
        }
        return new(composition, render, endRender, endComposition, ready, last, bitmap != 0, width, height, format, first, second);
    }

    private sealed record NoReadySurfacePass(int Composition, int Render, int EndRender, int EndComposition,
        int Ready, long Last, bool HasBitmap, uint Width, uint Height, int Format, uint? First, uint? Second);
}
