using System;
using System.IO;
using System.Linq;

namespace Common.Contract
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            var mode = args.Length > 0 ? args[0] : "check";
            if (mode != "generate" && mode != "check")
            {
                Console.Error.WriteLine("usage: Common.Contract generate|check [repo-root]");
                return 2;
            }

            var root = args.Length > 1 ? args[1] : RepoRoot.Find();
            var catalog = new ContractCatalog(typeof(Backpack).Assembly);
            var outputs = catalog.Render();

            if (mode == "generate")
            {
                foreach (var kv in outputs)
                {
                    var path = Path.Combine(root, kv.Key.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, kv.Value, new System.Text.UTF8Encoding(false));
                    Console.WriteLine("wrote " + kv.Key);
                }
                return 0;
            }

            var stale = ContractCheck.Compare(root, outputs);
            if (stale.Count == 0)
            {
                Console.WriteLine("contract is up to date (" + outputs.Count + " files)");
                return 0;
            }
            foreach (var s in stale) Console.Error.WriteLine(s);
            Console.Error.WriteLine("The public contract changed. If that is intended, run:");
            Console.Error.WriteLine("  dotnet run --project tools/Common.Contract -- generate");
            return 1;
        }
    }

    public static class RepoRoot
    {
        public static string Find()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Shared.Common.sln"))) dir = dir.Parent;
            if (dir == null) throw new InvalidOperationException("Shared.Common.sln not found above " + AppContext.BaseDirectory);
            return dir.FullName;
        }
    }

    public static class ContractCheck
    {
        /// <summary>Returns a message for each committed file that differs from the freshly generated one.</summary>
        public static System.Collections.Generic.List<string> Compare(string root, System.Collections.Generic.IDictionary<string, string> outputs)
        {
            var stale = new System.Collections.Generic.List<string>();
            foreach (var kv in outputs)
            {
                var path = Path.Combine(root, kv.Key.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(path)) { stale.Add("missing: " + kv.Key); continue; }
                var committed = File.ReadAllText(path).Replace("\r\n", "\n");
                if (committed == kv.Value) continue;
                stale.Add("stale: " + kv.Key + FirstDifference(committed, kv.Value));
            }
            return stale;
        }

        private static string FirstDifference(string committed, string generated)
        {
            var a = committed.Split('\n');
            var b = generated.Split('\n');
            var n = Math.Max(a.Length, b.Length);
            for (var i = 0; i < n; i++)
            {
                var x = i < a.Length ? a[i] : "<end of file>";
                var y = i < b.Length ? b[i] : "<end of file>";
                if (x != y) return $"\n  line {i + 1}\n  committed: {x}\n  generated: {y}";
            }
            return string.Empty;
        }
    }
}
