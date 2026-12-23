using System;
using System.Collections.Generic;
using System.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

namespace Common.ArchitectureTests {
  /// <summary>
  /// The architecture of Common.dll, codified. Each rule has a stable id; add new rules at the end and never reuse an id.
  /// The architecture the rules describe is documented in Docs/architecture/RULES.md.
  /// </summary>
  public static class ArchitectureRules {
    public static readonly System.Reflection.Assembly Library = typeof(Constants).Assembly;

    public static readonly Architecture Architecture = new ArchLoader().LoadAssemblies(Library).Build();

    /// <summary>Namespaces that hold behaviour (extension methods and utilities) rather than data.</summary>
    private static readonly string[] _behaviourNamespaces =
    {
            "System.Extensions", "System.Formatting", "System.Linq", "System.Linq.Expressions", "System.IO",
            "System.Globalization", "System.Reflection.Extensions", "Newtonsoft.Json"
        };

    /// <summary>Namespaces that hold data contracts. They sit at the bottom of the dependency order.</summary>
    internal static readonly string[] _dataNamespaces = { "Common.Models", "Common.Enums" };

    private static bool InLibrary(IType t) => t.Assembly != null && t.Assembly.Name == Library.GetName().Name;

    /// <summary>Exact namespace match, restricted to the library. Framework types such as System.Linq.Enumerable never match.</summary>
    internal static bool InNamespaces(IType t, IEnumerable<string> namespaces) => InLibrary(t) && namespaces.Contains(t.Namespace.FullName);

    /// <summary>One line per type in the library that depends on a matching target. Uses the ArchUnitNET architecture model.</summary>
    internal static IEnumerable<string> DependenciesBetween(Func<IType, bool> from, Func<IType, bool> to) {
      foreach (var type in Architecture.Types.Where(t => InLibrary(t) && from(t))) {
        foreach (var target in type.Dependencies.Select(d => d.Target).Where(t => InLibrary(t) && to(t)).Select(t => t.FullName).Distinct()) {
          yield return type.FullName + " depends on " + target;
        }
      }
    }

    public static IReadOnlyList<ArchitectureRule> All { get; } = new List<ArchitectureRule>
    {
            new ArchitectureRule("ARCH-001", "Data types do not depend on behaviour modules",
                "Models and enums are the stable core. They must not reach into extension modules, so the extension modules can change without rippling into data contracts.",
                () => DependenciesBetween(t => InNamespaces(t, _dataNamespaces), t => InNamespaces(t, _behaviourNamespaces))),

            new ArchitectureRule("ARCH-002", "Nothing depends on HttpHandler",
                "HttpHandler is the only networking type. Keeping it a leaf stops I/O leaking into the pure extension methods.",
                () => DependenciesBetween(t => t.FullName != "Common.HttpHandler", t => t.FullName == "Common.HttpHandler")),

            new ArchitectureRule("ARCH-003", "Only System, Microsoft and Newtonsoft.Json assemblies are referenced",
                "The library stays dependency-light. Adding a package reference must be a conscious, reviewed decision.",
                () => Library.GetReferencedAssemblies().Select(a => a.Name)
                    .Where(n => !(n == "netstandard" || n == "mscorlib" || n == "Newtonsoft.Json" || n.StartsWith("System.", StringComparison.Ordinal) || n.StartsWith("Microsoft.", StringComparison.Ordinal)))
                    .Select(n => "references assembly " + n)),

            new ArchitectureRule("ARCH-004", "Classes named *Exts or *Utils are static",
                "Extension holders carry no state or identity. Static classes make that explicit and keep them allocation-free.",
                () => Library.GetExportedTypes()
                    .Where(t => t.IsClass && (t.Name.EndsWith("Exts", StringComparison.Ordinal) || t.Name.EndsWith("Utils", StringComparison.Ordinal)) && !(t.IsAbstract && t.IsSealed))
                    .Select(t => t.FullName + " is not static")),

            new ArchitectureRule("ARCH-005", "Types named I<Name> are interfaces",
                "A leading I promises an interface. Callers must not be surprised by a class.",
                () => Library.GetExportedTypes()
                    .Where(t => t.Name.Length > 1 && t.Name[0] == 'I' && char.IsUpper(t.Name[1]) && !t.IsInterface)
                    .Select(t => t.FullName + " is named like an interface but is " + (t.IsAbstract ? "an abstract class" : "a class")),
                "Common.IBaseInterface is named like an interface but is an abstract class"),

            new ArchitectureRule("ARCH-006", "Attributes end with 'Attribute'; delegates end with 'EventHandler'",
                "Standard .NET naming, so the public API reads like the framework it extends.",
                () => Library.GetExportedTypes().Where(t => typeof(System.Attribute).IsAssignableFrom(t) && !t.Name.EndsWith("Attribute", StringComparison.Ordinal))
                    .Select(t => t.FullName + " derives from Attribute but is not named *Attribute")
                    .Concat(Library.GetExportedTypes().Where(t => typeof(MulticastDelegate).IsAssignableFrom(t) && !t.Name.EndsWith("EventHandler", StringComparison.Ordinal))
                        .Select(t => t.FullName + " is a delegate but is not named *EventHandler"))),

            new ArchitectureRule("ARCH-007", "No mutable public static state",
                "Mutable global state breaks thread safety and makes extension methods order-dependent. Use const or static readonly.",
                () => Library.GetExportedTypes().SelectMany(t => t.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)
                        .Where(f => !f.IsLiteral && !f.IsInitOnly).Select(f => t.FullName + "." + f.Name + " is a mutable public static field")),
                // Known debt. Changing a public field to const/readonly is a binary-breaking change, so it needs a major version.
                // Constants.random is a shared System.Random, which is not thread-safe.
                "Common.Backpack.FolderName is a mutable public static field",
                "Common.Constants.random is a mutable public static field",
                "System.Formatting.DataSizeExts.OneGb is a mutable public static field",
                "System.Formatting.DataSizeExts.OneKb is a mutable public static field",
                "System.Formatting.DataSizeExts.OneMb is a mutable public static field",
                "System.Formatting.DataSizeExts.OneTb is a mutable public static field",
                "System.Formatting.DateTimeExts.DateFormat is a mutable public static field",
                "System.Formatting.DateTimeExts.DayMonthFormat is a mutable public static field",
                "System.Formatting.DateTimeExts.ShortDayFormat is a mutable public static field",
                "System.Formatting.DateTimeExts.TimeFormat is a mutable public static field"),

            new ArchitectureRule("ARCH-008", "The namespace dependency graph is acyclic",
                "Cycles between modules make them impossible to split, test or evolve independently. Each entry names the namespaces in one cycle.",
                NamespaceCycles,
                "cycle: Common -> Common.Models -> Common",
                "cycle: System.Formatting -> System.Globalization -> System.Formatting"),

            new ArchitectureRule("STYLE-001", "Source lines are at most 100 columns (Google C# style)",
          "The Google C# style guide sets a 100 column limit. A formatter cannot wrap lines, so existing long lines are a per-file baseline "
          + "in line-length-baseline.txt: no file may get worse, and when a file improves its baseline must be lowered.",
          LineLengthViolations),

        new ArchitectureRule("ARCH-009", "Public types of the library live in the namespaces they have always lived in",
                "Moving a public type changes its identity for consumers. This pins the module list; adding a namespace is an API decision recorded in contracts/public-api.txt.",
                () => Library.GetExportedTypes().Select(t => t.Namespace ?? "(global)").Distinct()
                    .Where(n => !_allowedNamespaces.Contains(n)).Select(n => "unexpected public namespace " + n)),
        };

    private static readonly HashSet<string> _allowedNamespaces = new HashSet<string>(StringComparer.Ordinal)
    {
            "(global)", "Common", "Common.Attributes", "Common.Enums", "Common.Models", "Common.Properties", "Newtonsoft.Json", "System",
            "System.Extensions", "System.Formatting", "System.Globalization", "System.IO", "System.Linq", "System.Linq.Expressions",
            "System.Reflection.Extensions"
        };

    internal const int _maxLineLength = 100;

    private static readonly string[] _sourceRoots = { "src", "tests", "tools", "benchmarks" };

    /// <summary>Lines over the limit per source file, compared with line-length-baseline.txt (a ratchet).</summary>
    private static IEnumerable<string> LineLengthViolations() {
      var root = Contract.RepoRoot.Find();
      var baseline = new Dictionary<string, int>(StringComparer.Ordinal);
      var baselinePath = System.IO.Path.Combine(root, "tests", "Common.ArchitectureTests", "line-length-baseline.txt");
      foreach (var line in System.IO.File.ReadAllLines(baselinePath)) {
        var parts = line.Split(' ');
        if (parts.Length == 2 && !line.StartsWith("#", StringComparison.Ordinal)) {
          baseline[parts[0]] = int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
        }
      }
      foreach (var file in LongLineCounts(root)) {
        baseline.TryGetValue(file.Key, out var allowed);
        if (file.Value > allowed) {
          yield return $"{file.Key} has {file.Value} lines over {_maxLineLength} columns, baseline is {allowed}";
        } else if (file.Value < allowed) {
          yield return $"{file.Key} improved to {file.Value} lines over {_maxLineLength} columns: lower its baseline from {allowed}";
        }
      }
      foreach (var missing in baseline.Keys.Where(k => !System.IO.File.Exists(System.IO.Path.Combine(root, k)))) {
        yield return $"{missing} is in the baseline but no longer exists: remove it";
      }
    }

    /// <summary>Lines longer than the limit per file, ignoring generated code and lines that hold a URL (which cannot wrap).</summary>
    public static SortedDictionary<string, int> LongLineCounts(string root) {
      var counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
      foreach (var dir in _sourceRoots) {
        var path = System.IO.Path.Combine(root, dir);
        if (!System.IO.Directory.Exists(path)) {
          continue;
        }
        foreach (var file in System.IO.Directory.GetFiles(path, "*.cs", System.IO.SearchOption.AllDirectories)) {
          var relative = System.IO.Path.GetRelativePath(root, file).Replace('\\', '/');
          if (relative.Contains("/obj/") || relative.Contains("/bin/") || relative.EndsWith(".Designer.cs", StringComparison.Ordinal)) {
            continue;
          }
          var n = System.IO.File.ReadAllLines(file)
              .Count(l => l.Length > _maxLineLength && !l.Contains("http://") && !l.Contains("https://"));
          if (n > 0) {
            counts[relative] = n;
          }
        }
      }
      return counts;
    }

    /// <summary>Strongly connected components with more than one namespace, from the namespace dependency graph.</summary>
    private static IEnumerable<string> NamespaceCycles() {
      var graph = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
      foreach (var type in Architecture.Types.Where(InLibrary)) {
        var from = type.Namespace.FullName;
        if (!graph.TryGetValue(from, out var edges)) {
          graph[from] = edges = new SortedSet<string>(StringComparer.Ordinal);
        }

        foreach (var dep in type.Dependencies.Select(d => d.Target).Where(InLibrary)) {
          var to = dep.Namespace.FullName;
          if (to != from) {
            edges.Add(to);
          }
        }
      }
      foreach (var n in graph.Values.SelectMany(e => e).Distinct().ToList()) {
        if (!graph.ContainsKey(n)) {
          graph[n] = new SortedSet<string>(StringComparer.Ordinal);
        }
      }

      foreach (var scc in StronglyConnected(graph).Where(c => c.Count > 1)) {
        var nodes = scc.OrderBy(s => s, StringComparer.Ordinal).ToList();
        yield return "cycle: " + string.Join(" -> ", FindCycle(graph, nodes));
      }
    }

    private static List<string> FindCycle(IDictionary<string, SortedSet<string>> graph, List<string> component) {
      var inside = new HashSet<string>(component);
      var start = component[0];
      var path = new List<string> { start };
      bool Walk(string node, HashSet<string> seen) {
        foreach (var next in graph[node].Where(inside.Contains)) {
          if (next == start && path.Count > 1) { path.Add(start); return true; }
          if (!seen.Add(next)) {
            continue;
          }

          path.Add(next);
          if (Walk(next, seen)) {
            return true;
          }

          path.RemoveAt(path.Count - 1);
        }
        return false;
      }
      Walk(start, new HashSet<string> { start });
      return path;
    }

    private static List<List<string>> StronglyConnected(IDictionary<string, SortedSet<string>> graph) {
      var index = 0;
      var indices = new Dictionary<string, int>();
      var low = new Dictionary<string, int>();
      var stack = new Stack<string>();
      var onStack = new HashSet<string>();
      var result = new List<List<string>>();

      void Connect(string v) {
        indices[v] = low[v] = index++;
        stack.Push(v);
        onStack.Add(v);
        foreach (var w in graph[v]) {
          if (!indices.ContainsKey(w)) { Connect(w); low[v] = Math.Min(low[v], low[w]); } else if (onStack.Contains(w)) {
            low[v] = Math.Min(low[v], indices[w]);
          }
        }
        if (low[v] != indices[v]) {
          return;
        }

        var component = new List<string>();
        string x;
        do { x = stack.Pop(); onStack.Remove(x); component.Add(x); } while (x != v);
        result.Add(component);
      }

      foreach (var v in graph.Keys.ToList()) {
        if (!indices.ContainsKey(v)) {
          Connect(v);
        }
      }

      return result;
    }
  }
}
