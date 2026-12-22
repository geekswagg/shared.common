using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Common.ArchitectureTests
{
    /// <summary>
    /// Publishes the outcome of the architecture rules and the contract check as
    /// architecture-report.md (for humans and the CI job summary) and architecture-report.json (for tooling).
    /// The files are deterministic: no timestamps, sorted output.
    /// </summary>
    public static class ArchitectureReport
    {
        public static string OutputDirectory()
        {
            var fromEnv = Environment.GetEnvironmentVariable("ARCH_REPORT_DIR");
            return string.IsNullOrWhiteSpace(fromEnv) ? Path.Combine(Contract.RepoRoot.Find(), "artifacts", "architecture") : fromEnv;
        }

        public static void Write(IReadOnlyList<RuleResult> results, IReadOnlyList<string> staleContractFiles, string apiFingerprint)
        {
            var dir = OutputDirectory();
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "architecture-report.md"), Markdown(results, staleContractFiles, apiFingerprint), new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(dir, "architecture-report.json"), Json(results, staleContractFiles, apiFingerprint), new UTF8Encoding(false));
        }

        private static string Markdown(IReadOnlyList<RuleResult> results, IReadOnlyList<string> stale, string fingerprint)
        {
            var sb = new StringBuilder();
            var failed = results.Count(r => !r.Passed) + (stale.Count > 0 ? 1 : 0);
            sb.Append("# Architecture report\n\n");
            sb.Append(failed == 0 ? "**Result: PASS**" : "**Result: FAIL (" + failed + ")**").Append(" · API fingerprint `").Append(fingerprint.Substring(0, 16)).Append("`\n\n");
            sb.Append("| Rule | Title | Status | New | Known debt |\n|---|---|---|---:|---:|\n");
            foreach (var r in results)
                sb.Append("| ").Append(r.Rule.Id).Append(" | ").Append(r.Rule.Title).Append(" | ").Append(r.Status).Append(" | ")
                  .Append(r.NewViolations.Count + r.StaleExceptions.Count).Append(" | ").Append(r.AcceptedViolations.Count).Append(" |\n");
            sb.Append("| CONTRACT | Committed contract matches the compiled API | ").Append(stale.Count == 0 ? "PASS" : "FAIL").Append(" | ").Append(stale.Count).Append(" | 0 |\n");

            var detail = results.Where(r => r.NewViolations.Count + r.StaleExceptions.Count + r.AcceptedViolations.Count > 0).ToList();
            if (detail.Count > 0 || stale.Count > 0) sb.Append("\n## Details\n");
            foreach (var r in detail)
            {
                sb.Append("\n### ").Append(r.Rule.Id).Append(' ').Append(r.Rule.Title).Append("\n\n").Append(r.Rule.Rationale).Append("\n\n");
                foreach (var v in r.NewViolations) sb.Append("- violation: ").Append(v).Append('\n');
                foreach (var v in r.StaleExceptions) sb.Append("- stale exception, remove it: ").Append(v).Append('\n');
                foreach (var v in r.AcceptedViolations) sb.Append("- known debt: ").Append(v).Append('\n');
            }
            if (stale.Count > 0)
            {
                sb.Append("\n### CONTRACT\n\nRun `dotnet run --project tools/Common.Contract -- generate` and commit the result if the API change is intended.\n\n");
                foreach (var s in stale) sb.Append("- ").Append(s.Replace("\n", " ")).Append('\n');
            }
            return sb.ToString();
        }

        private static string Json(IReadOnlyList<RuleResult> results, IReadOnlyList<string> stale, string fingerprint)
        {
            var model = new SortedDictionary<string, object>(StringComparer.Ordinal)
            {
                ["apiSha256"] = fingerprint,
                ["passed"] = results.All(r => r.Passed) && stale.Count == 0,
                ["contractStale"] = stale.ToList(),
                ["rules"] = results.Select(r => new SortedDictionary<string, object>(StringComparer.Ordinal)
                {
                    ["id"] = r.Rule.Id,
                    ["title"] = r.Rule.Title,
                    ["status"] = r.Status,
                    ["newViolations"] = r.NewViolations,
                    ["staleExceptions"] = r.StaleExceptions,
                    ["knownDebt"] = r.AcceptedViolations
                }).ToList()
            };
            return JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true }).Replace("\r\n", "\n") + "\n";
        }
    }
}
