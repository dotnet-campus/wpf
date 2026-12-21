using System.IO;
using System.Windows;
using System.Windows.Media;

namespace NativeAcceptance.Pcore;

internal static partial class Program
{
    private static void ObserveMediaNaturalDuration()
    {
        Evidence["caseId"] = "M10-0015-public-natural-duration";
        string path = Path.Combine(output, "purevideo.avi");
        WriteMediaAsset(path, 0, includeAudio: false);
        string shortPath = Path.Combine(output, "short.avi");
        WpfGfxShape.ComAcceptance.MediaExportsTests.WriteSolidVideo(shortPath, frameCount: 9);
        var player = new MediaPlayer();
        Exception? failure = null;
        bool opened = false;
        player.MediaOpened += (_, _) => opened = true;
        player.MediaFailed += (_, e) => failure = e.ErrorException;
        try
        {
            Duration initial = player.NaturalDuration;
            player.Open(new Uri(path));
            WaitMedia(() => opened, () => failure, "Opened");
            Duration ready = player.NaturalDuration;
            player.Close();
            Duration closed = player.NaturalDuration;
            opened = false;
            player.Open(new Uri(shortPath));
            WaitMedia(() => opened, () => failure, "Short AVI Opened");
            bool shortAutomatic = player.HasVideo && !player.HasAudio && player.NaturalDuration == Duration.Automatic;
            Evidence["naturalDuration"] = new
            {
                InitialAutomatic = initial == Duration.Automatic,
                OpenedTicks = ready.HasTimeSpan ? (long?)ready.TimeSpan.Ticks : null,
                ClosedAutomatic = closed == Duration.Automatic,
                OpenedShortAviAutomatic = shortAutomatic
            };
            if (initial != Duration.Automatic || !ready.HasTimeSpan || ready.TimeSpan.Ticks <= 0 || closed != Duration.Automatic || !shortAutomatic)
                throw new InvalidOperationException("The public MediaPlayer did not preserve nonzero length and map zero length to Automatic.");
        }
        finally { player.Close(); }
    }
}
