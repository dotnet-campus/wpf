using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Windows;

namespace WpfGfxShape.ComAcceptance;

internal static partial class StrictRenderSupervisor
{
    internal static class ArcProbe
    {
        private static readonly string Root = AppContext.BaseDirectory;
        private static readonly string Results = Path.Combine(Root, "Results");
        private static readonly (double Rx, double Ry, double X, double Y, byte Large, int Pieces)[] Cases =
        [
            (double.NaN, 5, 10, 7, 0, 2), (8, double.NaN, 10, 7, 1, 3),
            (double.NaN, 5, 0, 0, 1, -1), (8, 5, 0, 0, 0, -1), (0, 5, 10, 7, 0, 0)
        ];

        private static string[] Gfx() => Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
            .Where(m => m.ModuleName.StartsWith("wpfgfx", StringComparison.OrdinalIgnoreCase)).Select(m => m.FileName).ToArray();

        internal static async Task<int> RunAsync(string[] args)
        {
            Directory.CreateDirectory(Results);
            string[] before = Gfx();
            if (before.Length != 0) return 2;
            if (args is [string dll, string directory]) return Sample(dll, directory);
            bool parent = args is ["parent"];
            if (!parent && args.Length != 0) return 64;
            int exit = parent ? await CompareAsync() : await StartAsync("parent", "parent");
            string[] after = Gfx();
            Save(Path.Combine(Results, parent ? "supervisor.json" : "observer.json"), new { pid = Environment.ProcessId, before, after, exit });
            return after.Length == 0 ? exit : 2;
        }

        private static async Task<int> StartAsync(string role, params string[] args)
        {
            using var process = new Process { StartInfo = new ProcessStartInfo(Environment.ProcessPath!) { WorkingDirectory = Root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true } };
            process.StartInfo.ArgumentList.Add("--m04-0011");
            foreach (string arg in args) process.StartInfo.ArgumentList.Add(arg);
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            bool timeout = !process.WaitForExit(role == "parent" ? 240000 : 60000);
            if (timeout) process.Kill(true);
            bool reaped = process.WaitForExit(10000);
            bool drained = Task.WaitAll([stdout, stderr], 10000);
            int exit = reaped ? process.ExitCode : -1;
            Save(Path.Combine(Results, role + "-process.json"), new { pid = process.Id, parent = Environment.ProcessId, timeout, reaped, drained, exit, stdout = drained ? await stdout : null, stderr = drained ? await stderr : null });
            return timeout || !reaped || !drained ? 124 : exit;
        }

        private static Dictionary<string, string> Manifest() => Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories)
            .Where(p => !p.StartsWith(Results + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            .Order(StringComparer.Ordinal).ToDictionary(p => Path.GetRelativePath(Root, p), Hash);

        private static async Task<int> CompareAsync()
        {
            string original = Path.Combine(Root, "Reference", "wpfgfx_cor3.dll"), candidate = Path.Combine(Root, "Native", "wpfgfx_cor3.dll");
            string source = File.ReadAllText(Path.Combine(Root, "official-source.txt")).Trim().Replace('\\', '/');
            using var certificate = X509Certificate.CreateFromSignedFile(original);
            var manifest = Manifest();
            Save(Path.Combine(Results, "manifest.json"), manifest);
            Save(Path.Combine(Results, "identity.json"), new { RuntimeId, source, certificate.Subject, official = Identity(original), native = Identity(candidate), harness = Identity(typeof(ArcProbe).Assembly.Location), runtime = Environment.Version.ToString(), config = File.ReadAllText(Path.Combine(Root, "WpfGfxShape.ComAcceptance.runtimeconfig.json")) });
            if (!source.Contains($"microsoft.windowsdesktop.app.runtime.{RuntimeId}/10.0.13/runtimes/{RuntimeId}/native/wpfgfx_cor3.dll", StringComparison.OrdinalIgnoreCase) || !certificate.Subject.Contains("Microsoft Corporation", StringComparison.Ordinal) || Environment.Version.ToString() != "10.0.13" || Hash(original) == Hash(candidate)) return 3;
            using (var stream = File.OpenRead(original)) AcceptancePaths.ValidateIdentity(stream, Hash(original));
            AcceptancePaths.ValidateCandidateIdentity(candidate);
            string[]? baseline = null;
            foreach (string role in new[] { "original", "repeat", "candidate" })
            {
                string directory = Path.Combine(Results, role);
                Directory.CreateDirectory(directory);
                if (await StartAsync(role, role == "candidate" ? candidate : original, directory) != 0) return 4;
                var rows = File.ReadAllLines(Path.Combine(directory, "points.txt"));
                if (!manifest.SequenceEqual(Manifest())) return 5;
                baseline ??= rows;
                int[] differences = Enumerable.Range(0, Cases.Length).Where(i => baseline[i] != rows[i]).ToArray();
                Save(Path.Combine(directory, "comparison.json"), new { differences, stablePackage = true });
                if (differences.Length != 0) return 1;
            }
            return 0;
        }

        private static unsafe int Sample(string dll, string directory)
        {
            nint handle = NativeLibrary.Load(dll);
            var arc = (delegate* unmanaged[Stdcall]<Point, Point, double, byte, byte, Point, void*, Point*, int*, void>)NativeLibrary.GetExport(handle, "MilUtility_ArcToBezier");
            var loaded = Gfx();
            Point* points = stackalloc Point[12];
            var rows = new List<string>();
            bool valid = true;
            foreach (var c in Cases)
            {
                for (int i = 0; i < 12; i++) points[i] = new(1000 + i, -1000 - i);
                int pieces = -99;
                arc(default, new(c.Rx, c.Ry), 30, c.Large, 1, new(c.X, c.Y), null, points, &pieces);
                valid &= pieces == c.Pieces;
                int written = c.Pieces == 0 ? 1 : Math.Max(0, 3 * c.Pieces);
                var values = new List<string>();
                for (int i = 0; i < 24; i++)
                {
                    double value = ((double*)points)[i];
                    double sentinel = (1000 + i / 2) * (i % 2 == 0 ? 1 : -1);
                    valid &= (value != sentinel) == (i / 2 < written);
                    values.Add(double.IsNaN(value) ? "NaN" : BitConverter.DoubleToUInt64Bits(value).ToString("X16"));
                }
                rows.Add($"{pieces}: {string.Join(' ', values)}");
            }
            File.WriteAllLines(Path.Combine(directory, "points.txt"), rows);
            var after = Gfx();
            Save(Path.Combine(directory, "sample.json"), new { pid = Environment.ProcessId, RuntimeId, loaded, after, valid, actualNative = Identity(loaded.Single()), harness = Hash(typeof(ArcProbe).Assembly.Location) });
            return valid && loaded.SequenceEqual([dll]) && after.SequenceEqual(loaded) ? 0 : 1;
        }
    }
}
