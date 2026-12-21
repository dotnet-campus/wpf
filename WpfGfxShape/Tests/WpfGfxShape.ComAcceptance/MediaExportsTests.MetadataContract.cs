using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenFactoryMediaChangesSourceThenMetadataQueriesMatchOriginal(bool audioFirst)
    {
        string video = Path.Combine(AcceptancePaths.Results, $"metadata-{Guid.NewGuid():N}.avi");
        WriteSolidVideo(video);
        string audio = CreatePcmInput();
        string missing = Path.ChangeExtension(video, ".missing.avi");
        string first = audioFirst ? audio : video;
        string second = audioFirst ? video : audio;

        var original = ObserveMetadataContract(false, first, missing, second);
        var candidate = ObserveMetadataContract(true, first, missing, second);

        Assert.AreEqual((0, 0u, 0, 0u, 0, 0L), (original.Initial.WidthHr, original.Initial.Width,
            original.Initial.HeightHr, original.Initial.Height, original.Initial.LengthHr, original.Initial.Length));
        Assert.AreEqual((audioFirst ? (byte)1 : (byte)0, audioFirst ? (byte)0 : (byte)1),
            (original.Opened.Audio, original.Opened.Video));
        Assert.AreEqual((audioFirst ? (byte)0 : (byte)1, audioFirst ? (byte)1 : (byte)0),
            (original.Reopened.Audio, original.Reopened.Video));
        Assert.IsTrue(original.Opened.Length > 0 && original.Reopened.Length > 0);
        Assert.AreEqual(original, candidate);
    }

    [TestMethod]
    [DataRow(false, 9, 0L)]
    [DataRow(false, 10, 10_000_000L)]
    [DataRow(false, 11, 10_000_000L)]
    [DataRow(false, 12, 10_000_000L)]
    [DataRow(false, 19, 10_000_000L)]
    [DataRow(false, 20, 20_000_000L)]
    [DataRow(false, 21, 20_000_000L)]
    [DataRow(true, 0, 12_500_000L)]
    public void WhenWavOrAviPrerollsThenPublicLengthMatchesOriginal(bool pcm, int frameCount, long originalTicks)
    {
        string path = Path.Combine(AcceptancePaths.Results, $"fractional-{Guid.NewGuid():N}.{(pcm ? "wav" : "avi")}");
        if (pcm) File.WriteAllBytes(path, StrictAudioInput.Bytes(20000));
        else WriteSolidVideo(path, frameCount: frameCount);
        string missing = path + (pcm ? ".missing.wav" : ".missing.avi");
        var original = ObserveMetadataContract(false, path, missing, path);
        var candidate = ObserveMetadataContract(true, path, missing, path);
        Assert.AreEqual((0, originalTicks, pcm ? (byte)1 : (byte)0, pcm ? (byte)0 : (byte)1),
            (original.Opened.LengthHr, original.Opened.Length, original.Opened.Audio, original.Opened.Video));
        Assert.AreEqual(original, candidate);
    }

    [STATestMethod]
    public void WhenOriginalPlayerHasNoLengthThenNaturalDurationIsAutomatic()
    {
        var player = new MediaPlayer();
        try { Assert.AreEqual(Duration.Automatic, player.NaturalDuration); }
        finally { player.Close(); }
    }

    [TestMethod]
    [DataRow("MILMediaHasVideo")]
    [DataRow("MILMediaHasAudio")]
    public void WhenPublicTrackExportReceivesNullMediaThenItPreservesOutput(string export)
    {
        foreach (string path in new[] { AcceptancePaths.OriginalDll, AcceptancePaths.AotDll })
        {
            nint library = NativeLibrary.Load(path);
            try
            {
                var getTrack = (delegate* unmanaged[Stdcall]<nint, byte*, int>)NativeLibrary.GetExport(library, export);
                byte output = 0xcc;
                int hr = getTrack(0, &output);
                TestContext.WriteLine($"{path}; {export}; hr=0x{hr:X8}; output=0x{output:X2}");
                Assert.AreEqual((unchecked((int)0x80070057), (byte)0xcc), (hr, output), path);
            }
            finally { NativeLibrary.Free(library); }
        }
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void WhenProcessExitIsNotifiedThenLiveTrackQueriesStillSucceed(bool candidate)
    {
        using var player = new SystemMedia(candidate);
        nint media = player.Media;
        void** slots = *(void***)media;
        Assert.AreEqual(0, ((delegate* unmanaged[Stdcall]<nint, int>)slots[23])(media));
        byte video = 0xcc, audio = 0xcc;
        int videoHr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)slots[16])(media, &video);
        int audioHr = ((delegate* unmanaged[Stdcall]<nint, byte*, int>)slots[17])(media, &audio);
        Assert.AreEqual((0, (byte)0, 0, (byte)0), (videoHr, video, audioHr, audio));
    }

    private MetadataLifecycle ObserveMetadataContract(bool candidate, string first, string missing, string second)
    {
        using var player = new SystemMedia(candidate);
        nint media = player.Media;
        void** slots = *(void***)media;
        var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)slots[3];
        var close = (delegate* unmanaged[Stdcall]<nint, int>)slots[5];
        var video = (delegate* unmanaged[Stdcall]<nint, byte*, int>)slots[16];
        var audio = (delegate* unmanaged[Stdcall]<nint, byte*, int>)slots[17];
        var height = (delegate* unmanaged[Stdcall]<nint, uint*, int>)slots[18];
        var width = (delegate* unmanaged[Stdcall]<nint, uint*, int>)slots[19];
        var length = (delegate* unmanaged[Stdcall]<nint, long*, int>)slots[20];

        MetadataSnapshot Read(string phase, bool settled = true, MetadataSnapshot? previous = null)
        {
            byte v = 0xcc, a = 0xcc;
            uint w = uint.MaxValue, h = uint.MaxValue;
            long ticks = long.MinValue;
            var snapshot = new MetadataSnapshot(video(media, &v), v, audio(media, &a), a,
                width(media, &w), w, height(media, &h), h, length(media, &ticks), ticks);
            if (snapshot != previous) TestContext.WriteLine($"candidate={candidate}; {phase}: {snapshot}");
            if (settled) Assert.AreEqual((0, 0), (snapshot.VideoHr, snapshot.AudioHr), phase);
            return snapshot;
        }

        void OpenAndWait(string path, bool failure)
        {
            int cursor = player.Events.Count;
            fixed (char* name = path) Assert.AreEqual(0, open(media, name));
            var timer = Stopwatch.StartNew();
            var previous = Read("Open-return", settled: false);
            string[] PhaseEvents() => player.Events.Skip(cursor).Where(e =>
                e.StartsWith("type=1;", StringComparison.Ordinal) || e.StartsWith("type=8;", StringComparison.Ordinal) ||
                e.StartsWith("type=11;", StringComparison.Ordinal)).ToArray();
            while (PhaseEvents().All(e => e.StartsWith("type=1;", StringComparison.Ordinal)) &&
                   timer.Elapsed < TimeSpan.FromSeconds(10))
            {
                player.WaitForNotification(TimeSpan.FromMilliseconds(25));
                previous = Read($"arrival +{timer.ElapsedMilliseconds}ms", settled: false, previous: previous);
            }
            var events = PhaseEvents();
            TestContext.WriteLine($"candidate={candidate}; {Path.GetExtension(path)}: {string.Join(" | ", events)}");
            string[] kinds = events.Select(e => e[..e.IndexOf(';')]).ToArray();
            CollectionAssert.AreEqual(failure ? new[] { "type=8" } : new[] { "type=1", "type=11" }, kinds);
        }

        var initial = Read("initial");
        int nullVideo = video(media, null), nullAudio = audio(media, null);
        TestContext.WriteLine($"candidate={candidate}; null tracks: video=0x{nullVideo:X8}; audio=0x{nullAudio:X8}");
        OpenAndWait(first, failure: false);
        var opened = Read("prerolled");
        OpenAndWait(missing, failure: true);
        var failed = Read("failed");
        Assert.AreEqual(0, close(media));
        var closed = Read("closed");
        OpenAndWait(second, failure: false);
        var reopened = Read("reopened");
        return new MetadataLifecycle(initial, opened, failed, closed, reopened, nullVideo, nullAudio);
    }

    private readonly record struct MetadataSnapshot(int VideoHr, byte Video, int AudioHr, byte Audio,
        int WidthHr, uint Width, int HeightHr, uint Height, int LengthHr, long Length);

    private readonly record struct MetadataLifecycle(MetadataSnapshot Initial, MetadataSnapshot Opened,
        MetadataSnapshot Failed, MetadataSnapshot Closed, MetadataSnapshot Reopened, int NullVideo, int NullAudio);
}
