using System.Runtime.InteropServices;
#if MEDIA_OPEN_MATRIX
using System.Buffers.Binary;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
#endif

namespace WpfGfxShape.ComAcceptance;

public sealed unsafe partial class MediaExportsTests
{
#if MEDIA_OPEN_MATRIX
    private const uint MatrixFailed = 8, MatrixPrerolled = 11;

    /// <summary>Compares both flag values through the public native media exports using only local sources.</summary>
    [TestMethod]
    public void WhenBothLibrariesOpenLocalMediaThenCanOpenAnyMediaMatrixMatches()
    {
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
        string originalHash = ValidateOfficialMediaIdentity(originalPath);
        string candidateHash = AcceptancePaths.ValidateCandidateIdentity(candidatePath);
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
            Architecture = RuntimeInformation.ProcessArchitecture.ToString(), Fixture = avi, FixtureSha256 = fixtureHash,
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
#endif

    private static string ValidateOfficialMediaIdentity(string path)
    {
        // Official Windows Desktop 10.0.13 hashes recorded by the r4 x64/x86 reference runs.
        string expectedSha = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X64 => "AD1C9DBBC2FCC2B274145727E8F04D5ADF49A0C9AE4D1A3C33EC969FCD5B4BF1",
            Architecture.X86 => "5EBD18E019D7D82144EE068A7D56F47200E2D82A2121E3F3A066DAA6AC36B834",
            _ => throw new PlatformNotSupportedException()
        };
        using FileStream binary = File.OpenRead(path);
        return AcceptancePaths.ValidateIdentity(binary, expectedSha);
    }
}
