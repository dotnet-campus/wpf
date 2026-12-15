#if MEDIA_OPEN_MATRIX
using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
    private const uint MatrixFailed = 8, MatrixPrerolled = 11;

    /// <summary>Compares both flag values through the public native media exports using only local sources.</summary>
    [TestMethod]
    public void WhenBothLibrariesOpenLocalMediaThenCanOpenAnyMediaMatrixMatches()
    {
        Assert.AreEqual(Architecture.X64, RuntimeInformation.ProcessArchitecture);
        string inputs = Path.Combine(AppContext.BaseDirectory, "inputs");
        string avi = Path.Combine(inputs, "purevideo.avi");
        var uri = new Uri(avi);
        Assert.IsTrue(uri.IsFile && !uri.IsUnc && string.IsNullOrEmpty(uri.Host));
        using FileStream fixture = File.OpenRead(avi);
        string fixtureHash = Convert.ToHexString(SHA256.HashData(fixture));
        string missing = Path.Combine(inputs, $"missing-{Guid.NewGuid():N}.avi");
        string invalid = Path.Combine(inputs, "invalid<name>.avi");
        Assert.IsFalse(File.Exists(missing) || Directory.Exists(missing));

        string originalPath = Path.Combine(inputs, "original", "wpfgfx_cor3.dll");
        string candidatePath = AcceptancePaths.AotDll;
        const string originalHash = "AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1";
        const string candidateHash = "026D8B79E4CB57DB6DD858B561791B5EE9FD39C925A89451047004D4884D208E";
        using (FileStream binary = File.OpenRead(originalPath))
            AcceptancePaths.ValidateIdentity(binary, originalHash);
        using (FileStream binary = File.OpenRead(candidatePath))
            AcceptancePaths.ValidateIdentity(binary, candidateHash);
        nint original = NativeLibrary.Load(originalPath);
        nint candidate = NativeLibrary.Load(candidatePath);
        Assert.AreNotEqual(original, candidate);

        var rows = new List<object>();
        var failures = new List<string>();
        foreach (byte flag in new byte[] { 0, 1 })
        {
            foreach (var (kind, source, expectedFailure) in new (string Kind, string Source, string? ExpectedFailure)[]
            {
                ("AviPath", avi, null), ("FileUri", uri.AbsoluteUri, null),
                ("MissingFile", missing, "0xC00D1197"), ("InvalidLocalPath", invalid, "0xC00D1325")
            })
            {
                string row = $"{kind}, canOpenAnyMedia={flag}";
                MatrixObservation baseline = ObserveLocalOpen(original, flag, source);
                MatrixObservation actual = ObserveLocalOpen(candidate, flag, source);
                if (!MatrixCompleted(baseline) || !MatrixCompleted(actual))
                    failures.Add($"{row}: incomplete or invalid native observation.");
                if (flag == 1 && expectedFailure is null && (!MatrixOpened(baseline) || !MatrixOpened(actual)))
                    failures.Add($"{row}: existing AVI did not preroll on the WPF flag.");
                if (expectedFailure is not null && (baseline.OpenHr != "0x00000000" ||
                    !baseline.Events.SequenceEqual([new MatrixEvent(MatrixFailed, expectedFailure)])))
                    failures.Add($"{row}: expected asynchronous original failure {expectedFailure}; got {MatrixSummary(baseline)}.");
                if (baseline.OpenHr != actual.OpenHr || !baseline.Events.SequenceEqual(actual.Events))
                    failures.Add($"{row}: original {MatrixSummary(baseline)}; candidate {MatrixSummary(actual)}.");
                rows.Add(new { Kind = kind, CanOpenAnyMedia = flag, Source = source, Original = baseline, Candidate = actual });
            }
        }

        string report = Path.Combine(AcceptancePaths.Results, "m01-0010-media-open-matrix.json");
        File.WriteAllText(report, JsonSerializer.Serialize(new
        {
            Fixture = avi, FixtureSha256 = fixtureHash,
            OriginalPath = originalPath, OriginalSha256 = originalHash,
            CandidatePath = candidatePath, CandidateSha256 = candidateHash,
            Passed = failures.Count == 0, Failures = failures, Rows = rows
        }, new JsonSerializerOptions { WriteIndented = true }));
        TestContext.AddResultFile(report);
        Assert.IsEmpty(failures, string.Join(Environment.NewLine, failures));
    }

    private static MatrixObservation ObserveLocalOpen(nint module, byte flag, string input)
    {
        var events = new System.Collections.Concurrent.ConcurrentQueue<MatrixEvent>();
        try
        {
            using var source = new SystemMedia(module, flag);
            var open = (delegate* unmanaged[Stdcall]<nint, char*, int>)NativeLibrary.GetExport(module, "MILMediaOpen");
            Volatile.Write(ref source.PacketCallback, (kind, packet) =>
            {
                if (kind is not (MatrixFailed or MatrixPrerolled)) return;
                int offset = packet.IndexOf("bytes=", StringComparison.Ordinal) + "bytes=".Length;
                byte[] bytes = Convert.FromHexString(packet.AsSpan(offset));
                int? hr = bytes.Length >= 8 ? BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4)) : null;
                events.Enqueue(new(kind, MatrixHr(hr)));
            });

            int openHr;
            fixed (char* name = input) openHr = open(source.Media, name);
            TimeSpan timeout = TimeSpan.FromSeconds(openHr >= 0 ? 10 : 1);
            var clock = Stopwatch.StartNew();
            while (events.IsEmpty && timeout - clock.Elapsed is { Ticks: > 0 } remaining)
                source.WaitForNotification(remaining);

            MatrixEvent[] deliveries = events.ToArray();
            source.Dispose();
            bool drained = source.DescriptorReleased.Task.Wait(TimeSpan.FromSeconds(10));
            if (drained) source._notification.Dispose();
            return new(MatrixHr(openHr), openHr >= 0 && deliveries.Length == 0, drained, source.CallbackError?.ToString(), deliveries);
        }
        catch (AssertFailedException error)
        {
            return new(null, false, false, error.Message, events.ToArray());
        }
    }

    private static bool MatrixCompleted(MatrixObservation observation) =>
        observation.OpenHr is not null && observation.Drained && observation.Error is null && !observation.TimedOut &&
        (observation.Events.Length == 0 || observation.Events is
        [{ Kind: MatrixPrerolled, HResult: "0x00000000" }] || observation.Events is
        [{ Kind: MatrixFailed, HResult: ['0', 'x', >= '8', ..] }]);

    private static bool MatrixOpened(MatrixObservation observation) =>
        observation.Events.Any(e => e.Kind == MatrixPrerolled);

    private static string? MatrixHr(int? hr) => hr is int value ? $"0x{unchecked((uint)value):X8}" : null;

    private static string MatrixSummary(MatrixObservation observation) =>
        $"Open={observation.OpenHr}, events=[{string.Join(", ", observation.Events.AsEnumerable())}], timeout={observation.TimedOut}, error={observation.Error}";

    private sealed record MatrixEvent(uint Kind, string? HResult);
    private sealed record MatrixObservation(string? OpenHr, bool TimedOut, bool Drained, string? Error, MatrixEvent[] Events);
}
#endif
