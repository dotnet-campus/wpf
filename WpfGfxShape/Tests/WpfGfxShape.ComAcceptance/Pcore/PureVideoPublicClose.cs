namespace NativeAcceptance.Pcore;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

internal static partial class Program
{
    private static void RenderPureVideoPublicClose()
    {
        const double seekSeconds = 0.5;
        const int postCloseSamples = 6;
        const int requiredBlackTail = 2;
        const string background = "00FF00FF";
        const string black = "000000FF";
        (int X, int Y)[] insidePoints = [(16, 8), (6, 4), (16, 4), (25, 4), (6, 8), (25, 8), (6, 11), (16, 11), (25, 11)];
        (int X, int Y)[] outsidePoints = [(2, 8), (2, 0), (16, 0), (30, 0), (30, 8), (2, 15), (16, 15), (30, 15)];
        var samples = new List<object>();
        var rejectedSamples = new List<int>();
        var clock = Stopwatch.StartNew();
        Evidence["caseId"] = "M01-0011-purevideo-public-close";
        Evidence["mediaFrames"] = samples;
        Evidence["sampling"] = new { format = "Pbgra32 (BGRA hex)", width = 32, height = 16,
            videoRect = new[] { 4, 2, 24, 12 }, inside = new[] { 16, 8 }, outside = new[] { 2, 8 },
            background, postCloseSamples, completion = "Distinct live Rendering times and fresh bitmap readbacks; no teardown completion assertion" };
        Evidence["coverageAcceptance"] = new { black, background, requiredBlackTail, rejectedSamples,
            reference = "r3/recheck x86 and x64 original: red/green before Close, black/green in all six subsequent captures",
            earlySamples = "Allow the previous red frame while Close is pending; outside must remain exact Lime throughout" };

        string path = Path.Combine(output, "m01-0011-purevideo.avi");
        WriteMediaAsset(path, 0, includeAudio: false);
        Evidence["asset"] = Identity(path);
        var player = new MediaPlayer { ScrubbingEnabled = true };
        Exception? failure = null;
        bool opened = false, closeAttempted = false;
        player.MediaOpened += (_, _) => opened = true;
        player.MediaFailed += (_, e) =>
        {
            failure = e.ErrorException;
            if (closeAttempted)
                Evidence["postCloseMediaFailure"] = new { error = failure.ToString(), elapsedMs = clock.Elapsed.TotalMilliseconds };
        };

        var visual = new DrawingVisual();
        var drawing = new VideoDrawing { Player = player, Rect = new Rect(4, 2, 24, 12) };
        using (DrawingContext context = visual.RenderOpen())
        {
            context.DrawRectangle(Brushes.Lime, null, new Rect(0, 0, 32, 16));
            context.DrawDrawing(drawing);
        }

        using var presentation = new HwndSource(new HwndSourceParameters("M01-0011 live video composition")
        {
            Width = 32, Height = 16, WindowStyle = unchecked((int)0x90000000)
        });
        presentation.RootVisual = visual;
        TimeSpan? renderingTime = null;
        int renderingCount = 0;
        EventHandler rendering = (_, e) =>
        {
            TimeSpan time = ((RenderingEventArgs)e).RenderingTime;
            if (time == renderingTime) return;
            renderingTime = time;
            renderingCount++;
        };
        CompositionTarget.Rendering += rendering;
        try
        {
            Checkpoint("m01-0011-open");
            WaitNextRender();
            bool preOpenMatchesOriginal = Capture("before-open", null);
            Checkpoint("m01-0011-before-open-captured");
            player.Open(new Uri(path));
            WaitMedia(() => opened, () => failure, "Opened");
            if (!player.HasVideo || player.HasAudio || !player.CanPause || player.NaturalVideoWidth <= 0 || player.NaturalVideoHeight <= 0)
                throw new InvalidOperationException("Unexpected purevideo metadata before Close.");

            player.Pause();
            player.Position = TimeSpan.FromSeconds(seekSeconds);
            WaitNextRender();
            player.Play();
            WaitMedia(() => player.Position.TotalSeconds >= seekSeconds + 0.3, () => failure, "pre-Close media clock");
            player.Pause();
            WaitNextRender();
            double position = player.Position.TotalSeconds;
            Evidence["preClosePositionSeconds"] = position;
            if (!Capture("before-close", 0) || position >= seekSeconds + 1)
                throw new InvalidOperationException("Expected a red-dominant video rectangle over exact Lime in the pre-Close media window.");

            Checkpoint("m01-0011-close-before");
            closeAttempted = true;
            player.Close();
            Evidence["closeReturnElapsedMs"] = clock.Elapsed.TotalMilliseconds;
            Checkpoint("m01-0011-close-returned");

            // Keep the live root, drawing, player and destination unchanged; each readback renders to a fresh bitmap.
            for (int sample = 1; sample <= postCloseSamples; sample++)
            {
                WaitNextRender();
                Capture("after-close", sample);
                Checkpoint($"m01-0011-after-close-{sample}");
            }
            if (rejectedSamples.Count != 0)
                throw new InvalidOperationException($"Close rectangle coverage mismatch in samples {string.Join(", ", rejectedSamples)}.");

            Checkpoint("m01-0011-pre-open-assertion");
            if (!preOpenMatchesOriginal)
                throw new InvalidOperationException("Before Open, expected all 9 inside pixels to be opaque black and all 8 outside pixels to be exact Lime.");
        }
        finally
        {
            CompositionTarget.Rendering -= rendering;
            if (!closeAttempted) player.Close();
        }

        void WaitNextRender()
        {
            int previous = renderingCount;
            WaitMedia(() => renderingCount > previous, () => closeAttempted ? null : failure, "next distinct live Rendering time");
            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Render);
        }

        bool Capture(string phase, int? sampleIndex)
        {
            byte[] pixels = CopyMedia(visual);
            var insideCoverage = insidePoints.Select(point => new { x = point.X, y = point.Y, pixel = ReadPixel(point) }).ToArray();
            var outsideCoverage = outsidePoints.Select(point => new { x = point.X, y = point.Y, pixel = ReadPixel(point) }).ToArray();
            bool allBlack = insideCoverage.All(point => point.pixel == black);
            bool allLime = outsideCoverage.All(point => point.pixel == background);
            if (sampleIndex is not int index)
            {
                Uri? source = player.Source;
                bool matchesOriginal = allBlack && allLime;
                Evidence["preOpenFrame"] = new { phase, elapsedMs = clock.Elapsed.TotalMilliseconds, renderingCount,
                    renderingTimeTicks = renderingTime?.Ticks, source, mediaOpened = opened, insideCoverage, outsideCoverage,
                    allBlack, allLime, matchesOriginal };
                if (source is not null || opened)
                    throw new InvalidOperationException("A media source was opened before the explicit Open call.");
                return matchesOriginal;
            }

            bool allRed = insidePoints.All(point => IsRed(pixels.AsSpan(PixelOffset(point), 4)));
            bool accepted = allLime && (index == 0 ? allRed
                : allBlack || (index <= postCloseSamples - requiredBlackTail && allRed));
            if (!accepted) rejectedSamples.Add(index);
            samples.Add(new { phase, index, elapsedMs = clock.Elapsed.TotalMilliseconds, renderingCount,
                renderingTimeTicks = renderingTime?.Ticks, inside = insideCoverage[0].pixel, outside = outsideCoverage[0].pixel,
                insideCoverage, outsideCoverage, allRed, allBlack, allLime, accepted });
            return accepted;

            string ReadPixel((int X, int Y) point) => Convert.ToHexString(pixels.AsSpan(PixelOffset(point), 4));
        }

        static int PixelOffset((int X, int Y) point) => (point.Y * 32 + point.X) * 4;

        static bool IsRed(ReadOnlySpan<byte> pixel) => pixel[3] == 255 && pixel[2] > pixel[0] && pixel[2] > pixel[1];
    }
}
