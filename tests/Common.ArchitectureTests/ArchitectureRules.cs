using System;
using System.Collections.Generic;
using System.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

namespace Common.ArchitectureTests
{
    /// <summary>
    /// The architecture of Common.dll, codified. Each rule has a stable id; add new rules at the end and never reuse an id.
    /// The architecture the rules describe is documented in Docs/architecture/RULES.md.
    /// </summary>
    public static class ArchitectureRules
    {
        public static readonly System.Reflection.Assembly Library = typeof(Backpack).Assembly;

        public static readonly Architecture Architecture = new ArchLoader().LoadAssemblies(Library).Build();

        /// <summary>Namespaces that hold behaviour (extension methods and utilities) rather than data.</summary>
        private static readonly string[] BehaviourNamespaces =
        {
            "System.Extensions", "System.Formatting", "System.Linq", "System.Linq.Expressions", "System.IO",
            "System.Globalization", "System.Reflection.Extensions", "Newtonsoft.Json"
        };

        /// <summary>Namespaces that hold data contracts. They sit at the bottom of the dependency order.</summary>
        internal static readonly string[] DataNamespaces = { "Common.Models", "Common.Enums" };

        private static bool InLibrary(IType t) => t.Assembly != null && t.Assembly.Name == Library.GetName().Name;

        /// <summary>Exact namespace match, restricted to the library. Framework types such as System.Linq.Enumerable never match.</summary>
        internal static bool InNamespaces(IType t, IEnumerable<string> namespaces) => InLibrary(t) && namespaces.Contains(t.Namespace.FullName);

        /// <summary>One line per type in the library that depends on a matching target. Uses the ArchUnitNET architecture model.</summary>
        internal static IEnumerable<string> DependenciesBetween(Func<IType, bool> from, Func<IType, bool> to)
        {
            foreach (var type in Architecture.Types.Where(t => InLibrary(t) && from(t)))
            {
                foreach (var target in type.Dependencies.Select(d => d.Target).Where(t => InLibrary(t) && to(t)).Select(t => t.FullName).Distinct())
                {
                    yield return type.FullName + " depends on " + target;
                }
            }
        }

        public static IReadOnlyList<ArchitectureRule> All { get; } = new List<ArchitectureRule>
        {
            new ArchitectureRule("ARCH-001", "Data types do not depend on behaviour modules",
                "Models and enums are the stable core. They must not reach into extension modules, so the extension modules can change without rippling into data contracts.",
                () => DependenciesBetween(t => InNamespaces(t, DataNamespaces), t => InNamespaces(t, BehaviourNamespaces))),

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

            new ArchitectureRule("ARCH-009", "Public types of the library live in the namespaces they have always lived in",
                "Moving a public type changes its identity for consumers. This pins the module list; adding a namespace is an API decision recorded in contracts/public-api.txt.",
                () => Library.GetExportedTypes().Select(t => t.Namespace ?? "(global)").Distinct()
                    .Where(n => !AllowedNamespaces.Contains(n)).Select(n => "unexpected public namespace " + n)),
        };

        private static readonly HashSet<string> AllowedNamespaces = new HashSet<string>(StringComparer.Ordinal)
        {
            "(global)", "Common", "Common.Attributes", "Common.Enums", "Common.Models", "Common.Properties", "Newtonsoft.Json", "System",
            "System.Extensions", "System.Formatting", "System.Globalization", "System.IO", "System.Linq", "System.Linq.Expressions",
            "System.Reflection.Extensions"
        };

        /// <summary>Strongly connected components with more than one namespace, from the namespace dependency graph.</summary>
        private static IEnumerable<string> NamespaceCycles()
        {
            var graph = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            foreach (var type in Architecture.Types.Where(InLibrary))
            {
                var from = type.Namespace.FullName;
                if (!graph.TryGetValue(from, out var edges)) graph[from] = edges = new SortedSet<string>(StringComparer.Ordinal);
                foreach (var dep in type.Dependencies.Select(d => d.Target).Where(InLibrary))
                {
                    var to = dep.Namespace.FullName;
                    if (to != from) edges.Add(to);
                }
            }
            foreach (var n in graph.Values.SelectMany(e => e).Distinct().ToList())
                if (!graph.ContainsKey(n)) graph[n] = new SortedSet<string>(StringComparer.Ordinal);

            foreach (var scc in StronglyConnected(graph).Where(c => c.Count > 1))
            {
                var nodes = scc.OrderBy(s => s, StringComparer.Ordinal).ToList();
                yield return "cycle: " + string.Join(" -> ", FindCycle(graph, nodes)) ;
            }
        }

        private static List<string> FindCycle(IDictionary<string, SortedSet<string>> graph, List<string> component)
        {
            var inside = new HashSet<string>(component);
            var start = component[0];
            var path = new List<string> { start };
            bool Walk(string node, HashSet<string> seen)
            {
                foreach (var next in graph[node].Where(inside.Contains))
                {
                    if (next == start && path.Count > 1) { path.Add(start); return true; }
                    if (!seen.Add(next)) continue;
                    path.Add(next);
                    if (Walk(next, seen)) return true;
                    path.RemoveAt(path.Count - 1);
                }
                return false;
            }
            Walk(start, new HashSet<string> { start });
            return path;
        }

        private static List<List<string>> StronglyConnected(IDictionary<string, SortedSet<string>> graph)
        {
            var index = 0;
            var indices = new Dictionary<string, int>();
            var low = new Dictionary<string, int>();
            var stack = new Stack<string>();
            var onStack = new HashSet<string>();
            var result = new List<List<string>>();

            void Connect(string v)
            {
                indices[v] = low[v] = index++;
                stack.Push(v);
                onStack.Add(v);
                foreach (var w in graph[v])
                {
                    if (!indices.ContainsKey(w)) { Connect(w); low[v] = Math.Min(low[v], low[w]); }
                    else if (onStack.Contains(w)) low[v] = Math.Min(low[v], indices[w]);
                }
                if (low[v] != indices[v]) return;
                var component = new List<string>();
                string x;
                do { x = stack.Pop(); onStack.Remove(x); component.Add(x); } while (x != v);
                result.Add(component);
            }

            foreach (var v in graph.Keys.ToList()) if (!indices.ContainsKey(v)) Connect(v);
            return result;
        }
    }
}
