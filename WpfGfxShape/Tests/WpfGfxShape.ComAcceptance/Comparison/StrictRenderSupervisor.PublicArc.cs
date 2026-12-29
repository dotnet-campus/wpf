using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace WpfGfxShape.ComAcceptance;

internal static partial class StrictRenderSupervisor
{
    internal const string PublicArc = "m04-0011-public";
    internal static bool IsPublicArc(string scene) => scene == PublicArc && AcceptancePaths.Metadata("StrictRenderOnly") == "true";
    private static readonly string[] ArcRoles = ["original", "original-repeat", "candidate"];
    private static JsonElement ArcJson(string path) => JsonSerializer.Deserialize<JsonElement>(File.ReadAllBytes(path));
    private static bool Graphics(string? path) => Path.GetFileName(path)?.StartsWith("wpfgfx_", StringComparison.OrdinalIgnoreCase) == true
        || string.Equals(Path.GetFileName(path), "wpfgfx.dll", StringComparison.OrdinalIgnoreCase);
    private static bool NoGraphics() => !Process.GetCurrentProcess().Modules.Cast<ProcessModule>().Any(m => Graphics(m.FileName));

    private static bool ArcPackage(string package, string evidence)
    {
        var files = ArcJson(Path.Combine(evidence, "package-manifest.json")).EnumerateArray().ToDictionary(f => f.GetProperty("path").GetString()!, f => f.GetProperty("sha256").GetString());
        var actual = Directory.EnumerateFiles(package, "*", SearchOption.AllDirectories).Select(p => Path.GetRelativePath(package, p))
            .Where(p => !p.StartsWith("Evidence\\", StringComparison.OrdinalIgnoreCase) && !p.StartsWith("Results\\", StringComparison.OrdinalIgnoreCase)).ToArray();
        return files.Count == actual.Length && actual.All(p => files.TryGetValue(p, out string? hash) && hash == Hash(Path.Combine(package, p)))
            && !File.Exists(Path.Combine(package, "wpfgfx_cor3.dll")) && Environment.Version.ToString() == "10.0.13"
            && FileVersionInfo.GetVersionInfo(Path.Combine(package, "PresentationCore.dll")).ProductVersion?.StartsWith("10.0.13", StringComparison.Ordinal) == true;
    }

    private static bool ArcRoleValid(string directory, string dll, int parentPid, out JsonElement result)
    {
        using var receipt = ReadReceipt(Path.Combine(directory, "result.json"));
        result = receipt.RootElement.Clone();
        var r = result;
        var p = ArcJson(Path.Combine(directory, "process.json"));
        string core = Path.Combine(AppContext.BaseDirectory, "PresentationCore.dll");
        bool IdentityMatches(string key, string path) => r.GetProperty(key).GetProperty("path").GetString() == path && r.GetProperty(key).GetProperty("sha256").GetString() == Hash(path);
        string?[] Gfx(string key) => r.GetProperty(key).EnumerateArray().Select(m => m.GetString()).Where(Graphics).ToArray();
        return Value(p, "exit") == "0" && Value(p, "timeout") == "false" && Value(p, "reaped") == "true" && Value(p, "drained") == "true" && Value(p, "killError") == "null"
            && p.GetProperty("parentPid").GetInt32() == parentPid && Value(p, "pid") == Value(r, "pid") && p.GetProperty("selected").GetString() == dll
            && Value(r, "exitCode") == "0" && r.GetProperty("stage").GetString() == "public-arc-completed" && r.GetProperty("caseId").GetString() == PublicArc
            && r.GetProperty("apartment").GetString() == "STA" && r.GetProperty("processArchitecture").GetString() == RuntimeInformation.ProcessArchitecture.ToString()
            && IdentityMatches("PresentationCore", core) && IdentityMatches("actualNative", dll) && IdentityMatches("candidate", dll)
            && IdentityMatches("harness", typeof(StrictRenderSupervisor).Assembly.Location) && r.GetProperty("mvid").GetGuid() == typeof(StrictRenderSupervisor).Module.ModuleVersionId
            && Gfx("baseline").Length == 0 && Gfx("preSceneModules").SequenceEqual([dll]) && Gfx("finalModules").SequenceEqual([dll]) && ModuleGate(r, dll)
            && r.GetProperty("requests").EnumerateArray().Any(q => q.GetProperty("owner").GetString() == r.GetProperty("consumer").GetString() && q.GetProperty("selected").GetString() == dll && q.GetProperty("name").GetString() is "wpfgfx_cor3.dll" or "wpfgfx_cor3")
            && r.GetProperty("arcs").GetArrayLength() == 5 && r.TryGetProperty("cleanup", out _);
    }

    private static bool ArcStructure(JsonElement result)
    {
        int[] counts = [2, 3, 0, 0, 1];
        static bool At(JsonElement point, double x, double y) => point.GetProperty("x").GetProperty("bits").GetString() == BitConverter.DoubleToUInt64Bits(x).ToString("X16")
            && point.GetProperty("y").GetProperty("bits").GetString() == BitConverter.DoubleToUInt64Bits(y).ToString("X16");
        for (int i = 0; i < counts.Length; i++)
        {
            var arc = result.GetProperty("arcs")[i];
            if (Value(arc, "exception") != "null" || Value(arc, "figureCount") != "1" || arc.GetProperty("figures").GetArrayLength() != 1) return false;
            var figure = arc.GetProperty("figures")[0];
            var segments = figure.GetProperty("segments");
            if (!At(figure.GetProperty("start"), 3, 4) || segments.GetArrayLength() != counts[i] || figure.GetProperty("segmentCount").GetInt32() != counts[i]) return false;
            for (int j = 0; j < counts[i]; j++)
            {
                var segment = segments[j];
                if (segment.GetProperty("type").GetString() != (i == 4 ? "LineSegment" : "BezierSegment") || segment.GetProperty("points").GetArrayLength() != (i == 4 ? 1 : 3)) return false;
            }
            if (i < 2 && !At(segments[counts[i] - 1].GetProperty("points")[2], 13, 11)) return false;
        }
        return true;
    }

    private static bool SameArc(JsonElement a, JsonElement b) => new[] { "arcs", "consumer", "sceneInput", "cleanup", "caseId" }.All(key => Value(a, key) == Value(b, key));

    private static async Task<int> ComparePublicArcAsync(string package, string evidence, string official, string candidate)
    {
        var rows = new JsonElement[3];
        string status = "MissingEvidence";
        for (int i = 0; i < rows.Length; i++)
        {
            if (!NoGraphics() || !ArcPackage(package, evidence)) break;
            string directory = Path.Combine(evidence, ArcRoles[i]), dll = i == 2 ? candidate : official;
            int exit = await RunChildAsync(package, dll, directory).ConfigureAwait(false);
            if (exit != 0 || !ArcRoleValid(directory, dll, Environment.ProcessId, out rows[i])) break;
            if (i == 1 && !SameArc(rows[0], rows[1])) { status = "OracleUnstable"; break; }
            if (i == 1 && !ArcStructure(rows[0])) { status = "OracleStructureMismatch"; break; }
            if (i == 2) status = SameArc(rows[0], rows[2]) ? "Matched" : "Different";
        }
        Save(Path.Combine(evidence, "parent-after.json"), new { pid = Environment.ProcessId, modules = Modules() });
        Save(Path.Combine(evidence, "comparison.json"), new { scene = PublicArc, RuntimeId, runtime = Environment.Version.ToString(), status, passed = status == "Matched" && NoGraphics() });
        return status == "Matched" && NoGraphics() ? 0 : 1;
    }

    internal static int AuditPublicArc(string package, string summary)
    {
        string evidence = Path.Combine(package, "Evidence");
        var parent = ArcJson(Path.Combine(evidence, "parent-process.json"));
        int pid = parent.GetProperty("pid").GetInt32(), observer = parent.GetProperty("observerPid").GetInt32();
        bool Zero(string name, int expected)
        {
            var sample = ArcJson(Path.Combine(evidence, name + ".json"));
            return sample.GetProperty("pid").GetInt32() == expected && !sample.GetProperty("modules").EnumerateArray().Any(m => Graphics(m.GetProperty("path").GetString()));
        }
        bool parentGate = Zero("parent-before", pid) && Zero("parent-after", pid) && Zero("observer-before", observer) && Zero("observer-after", observer)
            && Value(parent, "timedOut") == "false" && Value(parent, "drained") == "true" && Value(parent, "reaped") == "true";
        string official = Path.Combine(package, "Reference", "wpfgfx_cor3.dll"), candidate = Path.Combine(package, "Native", "wpfgfx_cor3.dll");
        using var stream = File.OpenRead(official);
        string referenceHash = AcceptancePaths.ValidateIdentity(stream, Hash(official));
        string candidateHash = AcceptancePaths.ValidateCandidateIdentity(candidate);
        bool frozen = ArcPackage(package, evidence) && referenceHash != candidateHash;
        var rows = new JsonElement[3];
        var ids = new HashSet<int> { pid, observer, Environment.ProcessId };
        bool Valid(int i)
        {
            string directory = Path.Combine(evidence, ArcRoles[i]);
            return File.Exists(Path.Combine(directory, "process.json")) && ArcRoleValid(directory, i == 2 ? candidate : official, pid, out rows[i]) && ids.Add(rows[i].GetProperty("pid").GetInt32());
        }
        bool originals = Valid(0) && Valid(1);
        bool stable = originals && SameArc(rows[0], rows[1]);
        bool structure = stable && ArcStructure(rows[0]);
        bool translated = structure && Valid(2);
        string status = !originals ? "MissingEvidence" : !stable ? "OracleUnstable" : !structure ? "OracleStructureMismatch" : !translated ? "MissingEvidence" : SameArc(rows[0], rows[2]) ? "Matched" : "Different";
        bool auditZero = NoGraphics();
        bool passed = status == "Matched" && parentGate && frozen && auditZero && ids.Count == 6 && Value(parent, "exit") == "0" && ArcJson(Path.Combine(evidence, "comparison.json")).GetProperty("status").GetString() == status;
        Save(summary, new { passed, status, RuntimeId, pid, observer, audit = Environment.ProcessId, auditZero, parentGate, frozen, referenceHash, candidateHash, originals, stable, structure, translated, manifest = Hash(Path.Combine(evidence, "package-manifest.json")), presentationCore = Identity(Path.Combine(package, "PresentationCore.dll")) });
        return passed ? 0 : 1;
    }

    private static void ExportPublicArc(string evidence, string results)
    {
        foreach (string role in ArcRoles)
        {
            string path = Path.Combine(evidence, role, "result.json");
            if (!File.Exists(path)) continue;
            var receipt = ArcJson(path);
            Save(Path.Combine(results, role + "-geometry.json"), receipt.EnumerateObject().Where(p => p.Name is not ("baseline" or "preSceneModules" or "moduleEvidence" or "finalModules")).ToDictionary(p => p.Name, p => p.Value));
        }
        string identity = Path.Combine(evidence, "identities.json");
        if (File.Exists(identity)) File.Copy(identity, Path.Combine(results, "identities.json"));
    }
}
