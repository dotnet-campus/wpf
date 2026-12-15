using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    private const uint PcmOpened = 1, PcmEnded = 7, PcmFailed = 8, PcmPrerolled = 11;
    private const long PcmDuration = 40_000_000;

    /// <summary>Establishes the original PCM callback baseline without invoking the candidate.</summary>
    [TestMethod]
    public void WhenOriginalPcmIsOpenedThenPrerollDeliveryIsObserved()
    {
        string fixture = CreatePcmInput();
        PcmObservation original = ObservePcm(fixture, candidate: false);
        RequireOriginalPcmPreroll(original);
    }

    /// <summary>Compares PCM notifications before and after an explicit play request in both native libraries.</summary>
    [TestMethod]
    public void WhenBothLibrariesOpenPcmThenPrerollDeliveryMatches()
    {
        string fixture = CreatePcmInput();
        PcmObservation original = ObservePcm(fixture, candidate: false);
        PcmObservation candidate = ObservePcm(fixture, candidate: true);
        Assert.AreNotEqual(original.Sha256, candidate.Sha256, "The comparison requires two distinct native binaries.");
        RequireOriginalPcmPreroll(original);
        RequireSuccessfulPcm(candidate);
        CollectionAssert.AreEqual(PcmContract(original), PcmContract(candidate),
            "Ordered Opened/Prerolled/Failed packets, phase and callback metadata must match.");
    }

    private static string CreatePcmInput()
    {
        string path = Path.Combine(AcceptancePaths.Results, $"m01-0036-{Guid.NewGuid():N}.wav");
        File.WriteAllBytes(path, StrictAudioInput.Bytes());
        return path;
    }

    private PcmObservation ObservePcm(string fixture, bool candidate)
    {
        string path = candidate ? AcceptancePaths.AotDll : AcceptancePaths.OriginalDll;
        string hash;
        using (FileStream binary = File.OpenRead(path))
            hash = AcceptancePaths.ValidateIdentity(binary, expectedSha: null);
        string role = candidate ? "candidate" : "original";
        TestContext.WriteLine($"M01-0036 {role}: {path}; SHA256={hash}");
        using var source = new SystemMedia(candidate);
        nint media = source.Media;
        nint module = NativeLibrary.Load(path);
        var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)NativeLibrary.GetExport(module, "MILMediaOpen");
        var rate = (delegate* unmanaged[Stdcall]<nint, double, int>)NativeLibrary.GetExport(module, "MILMediaSetRate");
        var position = (delegate* unmanaged[Stdcall]<nint, long*, int>)NativeLibrary.GetExport(module, "MILMediaGetPosition");
        var hasAudio = (delegate* unmanaged[Stdcall]<nint, byte*, int>)NativeLibrary.GetExport(module, "MILMediaHasAudio");
        var hasVideo = (delegate* unmanaged[Stdcall]<nint, byte*, int>)NativeLibrary.GetExport(module, "MILMediaHasVideo");
        var length = (delegate* unmanaged[Stdcall]<nint, long*, int>)NativeLibrary.GetExport(module, "MILMediaGetMediaLength");
        var width = (delegate* unmanaged[Stdcall]<nint, uint*, int>)NativeLibrary.GetExport(module, "MILMediaGetNaturalWidth");
        var height = (delegate* unmanaged[Stdcall]<nint, uint*, int>)NativeLibrary.GetExport(module, "MILMediaGetNaturalHeight");
        int endpointHr = GetPcmRenderEndpoint();
        var clock = Stopwatch.StartNew();
        var gate = new object();
        var events = new List<PcmEvent>();
        string phase = "OpenOnly";
        Volatile.Write(ref source.PacketCallback, (kind, packet) =>
        {
            lock (gate)
            {
                double at = clock.Elapsed.TotalMilliseconds;
                PcmMetadata? metadata = null;
                // Once release starts, queued callbacks still count but no longer own a media pointer.
                if (phase != "Releasing" && kind is (PcmOpened or PcmPrerolled or PcmFailed))
                {
                    byte audio = 0xCC, video = 0xCC;
                    long duration = -1;
                    uint w = uint.MaxValue, h = uint.MaxValue;
                    metadata = new(hasAudio(media, &audio), audio, hasVideo(media, &video), video,
                        length(media, &duration), duration, width(media, &w), w, height(media, &h), h);
                }
                events.Add(new(kind, phase, at, packet, metadata));
            }
        });

        bool Seen(uint kind)
        {
            lock (gate) return events.Exists(e => e.Kind == kind);
        }

        void WaitFor(Func<bool> condition, TimeSpan limit)
        {
            TimeSpan deadline = clock.Elapsed + limit;
            while (!condition() && deadline - clock.Elapsed is { Ticks: > 0 } remaining)
                source.WaitForNotification(remaining);
        }

        int openHr;
        int? rateHr = null, beforePlayPositionHr = null;
        long beforePlayPosition = -1;
        double openReturnedAt;
        double? playAt = null, playReturnedAt = null;
        try
        {
            fixed (char* name = fixture) openHr = open(media, name);
            openReturnedAt = clock.Elapsed.TotalMilliseconds;
            if (openHr >= 0)
            {
                WaitFor(() => Seen(PcmOpened) || Seen(PcmFailed), TimeSpan.FromSeconds(15));
                if (Seen(PcmOpened) && !Seen(PcmFailed))
                {
                    // Observe longer than the clip before requesting playback, so implicit playback is visible.
                    WaitFor(() => Seen(PcmFailed) || Seen(PcmEnded), TimeSpan.FromSeconds(5));
                    beforePlayPositionHr = position(media, &beforePlayPosition);
                    if (!Seen(PcmFailed) && !Seen(PcmEnded))
                    {
                        lock (gate)
                        {
                            phase = "AfterPlayRequest";
                            playAt = clock.Elapsed.TotalMilliseconds;
                        }
                        rateHr = rate(media, 1);
                        playReturnedAt = clock.Elapsed.TotalMilliseconds;
                        if (rateHr >= 0)
                            WaitFor(() => Seen(PcmEnded) || Seen(PcmFailed), TimeSpan.FromSeconds(15));
                    }
                }
            }
        }
        finally
        {
            lock (gate) phase = "Releasing";
            source.Dispose();
        }

        bool drained = source.DescriptorReleased.Task.Wait(TimeSpan.FromSeconds(15));
        PcmEvent[] deliveries;
        lock (gate) deliveries = events.ToArray();
        var counts = new[] { PcmOpened, PcmPrerolled, PcmFailed, PcmEnded }.Select(kind => new
        {
            Kind = kind,
            OpenOnly = deliveries.Count(e => e.Kind == kind && e.Phase == "OpenOnly"),
            AfterPlayRequest = deliveries.Count(e => e.Kind == kind && e.Phase == "AfterPlayRequest"),
            Releasing = deliveries.Count(e => e.Kind == kind && e.Phase == "Releasing")
        });
        var observation = new PcmObservation(role, path, hash, endpointHr, openHr, rateHr,
            openReturnedAt, playAt, playReturnedAt, beforePlayPositionHr, beforePlayPosition, deliveries);
        string evidence = JsonSerializer.Serialize(new
        {
            Architecture = RuntimeInformation.ProcessArchitecture.ToString(), Fixture = fixture,
            FixtureSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(fixture))),
            DescriptorDrained = drained, Observation = observation, Counts = counts
        }, new JsonSerializerOptions { WriteIndented = true });
        TestContext.WriteLine(evidence);
        File.WriteAllText(Path.ChangeExtension(fixture, $"{role}.json"), evidence);
        Assert.IsTrue(drained, $"{role}: event descriptor was not released after draining callbacks.");
        Assert.IsNull(source.CallbackError, source.CallbackError?.ToString());
        return observation;
    }

    private static void RequireOriginalPcmPreroll(PcmObservation original)
    {
        RequireSuccessfulPcm(original);
        PcmEvent[] notifications = original.Events.Where(e => e.Kind is PcmOpened or PcmPrerolled or PcmFailed).ToArray();
        CollectionAssert.AreEqual(new[] { (PcmOpened, "OpenOnly"), (PcmPrerolled, "OpenOnly") },
            notifications.Select(e => (e.Kind, e.Phase)).ToArray(), "Original: exactly one Opened then one Prerolled before Play.");
        Assert.AreEqual(new PcmMetadata(0, 1, 0, 0, 0, PcmDuration, 0, 0, 0, 0), notifications[1].Metadata,
            "Original: Prerolled exposes PCM metadata inside the callback.");
    }

    private static void RequireSuccessfulPcm(PcmObservation observation)
    {
        string role = observation.Role;
        Assert.AreEqual(0, observation.EndpointHr, $"{role}: default multimedia render endpoint unavailable (0x{observation.EndpointHr:X8}); PCM success not verified.");
        Assert.AreEqual(0, observation.OpenHr, $"{role}: MILMediaOpen");
        Assert.IsFalse(observation.Events.Any(e => e.Kind == PcmFailed), $"{role}: Failed(8) was delivered.");
        PcmEvent[] opened = observation.Events.Where(e => e.Kind == PcmOpened).ToArray();
        Assert.HasCount(1, opened, $"{role}: Opened(1) count");
        Assert.AreEqual("OpenOnly", opened[0].Phase, $"{role}: Opened(1) must precede Play.");
        Assert.AreEqual(0, observation.BeforePlayPositionHr, $"{role}: pre-play position HRESULT");
        Assert.IsTrue(observation.BeforePlayPosition >= 0 && observation.BeforePlayPosition < PcmDuration,
            $"{role}: the clip must not run to completion before Play.");
        Assert.AreEqual(0, observation.RateHr, $"{role}: MILMediaSetRate(1)");
        CollectionAssert.AreEqual(new[] { "AfterPlayRequest" }, observation.Events.Where(e => e.Kind == PcmEnded).Select(e => e.Phase).ToArray(),
            $"{role}: require one actual Ended(7) callback after Play, not a timeout.");
    }

    private static object[] PcmContract(PcmObservation observation) => observation.Events
        .Where(e => e.Kind is PcmOpened or PcmPrerolled or PcmFailed)
        // Opened is asynchronous: its callback may run before or after metadata publication.
        .Select(e => (object)(e.Kind, e.Phase, e.Packet, e.Kind == PcmPrerolled ? e.Metadata : null)).ToArray();

    private static int GetPcmRenderEndpoint()
    {
        Guid clsid = new("BCDE0395-E52F-467C-8E3D-C4579291692E"), iid = new("A95664D2-9614-4F35-A746-DE8DB63617E6");
        nint enumerator = 0, device = 0;
        try
        {
            int hr = PcmCoCreateInstance(&clsid, 0, 1, &iid, &enumerator);
            if (hr < 0) return hr;
            return ((delegate* unmanaged[Stdcall]<nint, int, int, nint*, int>)(*(void***)enumerator)[4])(enumerator, 0, 1, &device);
        }
        finally
        {
            Release(device);
            Release(enumerator);
        }
    }

    [DllImport("ole32.dll", EntryPoint = "CoCreateInstance", ExactSpelling = true)]
    private static extern int PcmCoCreateInstance(Guid* clsid, nint outer, uint context, Guid* iid, nint* instance);

    private sealed record PcmMetadata(int HasAudioHr, byte HasAudio, int HasVideoHr, byte HasVideo,
        int LengthHr, long Length, int WidthHr, uint Width, int HeightHr, uint Height);
    private sealed record PcmEvent(uint Kind, string Phase, double Milliseconds, string Packet, PcmMetadata? Metadata);
    private sealed record PcmObservation(string Role, string Dll, string Sha256, int EndpointHr, int OpenHr, int? RateHr,
        double OpenReturnedMilliseconds, double? PlayMilliseconds, double? PlayReturnedMilliseconds,
        int? BeforePlayPositionHr, long BeforePlayPosition, PcmEvent[] Events);
}
