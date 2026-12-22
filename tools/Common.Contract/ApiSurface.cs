using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Common.Contract
{
    /// <summary>One public type of the assembly with its sorted, formatted public members.</summary>
    public sealed class TypeContract
    {
        public string FullName { get; set; }
        public string Namespace { get; set; }
        public string Name { get; set; }
        /// <summary>class, static class, abstract class, sealed class, struct, enum, interface, delegate or attribute.</summary>
        public string Kind { get; set; }
        public string Declaration { get; set; }
        public List<string> Members { get; } = new List<string>();
        /// <summary>For static classes: the type each extension method extends, with the method count.</summary>
        public SortedDictionary<string, int> Extends { get; } = new SortedDictionary<string, int>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Extracts the public API of an assembly by reflection. The output is fully deterministic:
    /// everything is sorted ordinally and nothing depends on time, machine or culture.
    /// </summary>
    public static class ApiSurface
    {
        public static IReadOnlyList<TypeContract> Extract(Assembly assembly)
        {
            var result = new List<TypeContract>();
            foreach (var type in assembly.GetTypes().Where(IsVisible).OrderBy(t => t.FullName, StringComparer.Ordinal))
            {
                result.Add(Describe(type));
            }
            return result;
        }

        private static bool IsVisible(Type t)
        {
            if (t.IsPublic) return true;
            return t.IsNestedPublic && IsVisible(t.DeclaringType);
        }

        private static TypeContract Describe(Type type)
        {
            var contract = new TypeContract
            {
                FullName = type.FullName,
                Namespace = type.Namespace ?? string.Empty,
                Name = type.Name,
                Kind = KindOf(type),
                Declaration = Declaration(type)
            };

            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                                       | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var members = new List<string>();

            foreach (var c in type.GetConstructors(flags).Where(IsExposed))
            {
                members.Add($"{Access(c)} {type.Name.Split('`')[0]}({Params(c.GetParameters())})");
            }

            foreach (var m in type.GetMethods(flags).Where(m => !m.IsSpecialName && IsExposed(m)))
            {
                members.Add(MethodSignature(m));
                if (type.IsAbstract && type.IsSealed && IsExtension(m))
                {
                    var extended = Format(m.GetParameters()[0].ParameterType);
                    contract.Extends.TryGetValue(extended, out var n);
                    contract.Extends[extended] = n + 1;
                }
            }

            foreach (var p in type.GetProperties(flags).Where(p => (p.GetMethod != null && IsExposed(p.GetMethod)) || (p.SetMethod != null && IsExposed(p.SetMethod))))
            {
                members.Add(PropertySignature(p));
            }

            foreach (var f in type.GetFields(flags).Where(f => (f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly) && !f.IsSpecialName))
            {
                members.Add(FieldSignature(f));
            }

            foreach (var e in type.GetEvents(flags).Where(e => e.AddMethod != null && IsExposed(e.AddMethod)))
            {
                members.Add($"{Access(e.AddMethod)}{Static(e.AddMethod)} event {Format(e.EventHandlerType)} {e.Name}");
            }

            contract.Members.AddRange(members.Distinct(StringComparer.Ordinal).OrderBy(s => s, StringComparer.Ordinal));
            return contract;
        }

        private static bool IsExposed(MethodBase m) => m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly;

        private static bool IsExtension(MethodInfo m) =>
            m.IsStatic && m.CustomAttributes.Any(a => a.AttributeType.FullName == "System.Runtime.CompilerServices.ExtensionAttribute");

        private static string KindOf(Type t)
        {
            if (t.IsEnum) return "enum";
            if (t.IsInterface) return "interface";
            if (t.IsValueType) return "struct";
            if (typeof(Delegate).IsAssignableFrom(t)) return "delegate";
            if (typeof(Attribute).IsAssignableFrom(t)) return "attribute";
            if (t.IsAbstract && t.IsSealed) return "static class";
            if (t.IsAbstract) return "abstract class";
            if (t.IsSealed) return "sealed class";
            return "class";
        }

        private static string Declaration(Type t)
        {
            var sb = new StringBuilder();
            sb.Append(t.IsPublic || t.IsNestedPublic ? "public " : "protected ");
            switch (KindOf(t))
            {
                case "enum": sb.Append("enum "); break;
                case "interface": sb.Append("interface "); break;
                case "struct": sb.Append("struct "); break;
                case "delegate": sb.Append("delegate "); break;
                case "static class": sb.Append("static class "); break;
                case "abstract class": sb.Append("abstract class "); break;
                case "sealed class": sb.Append("sealed class "); break;
                default: sb.Append("class "); break;
            }
            sb.Append(Format(t, withNamespace: false));
            if (t.IsEnum)
            {
                sb.Append(" : ").Append(Format(Enum.GetUnderlyingType(t)));
                return sb.ToString();
            }
            var bases = new List<string>();
            if (t.BaseType != null && t.BaseType != typeof(object) && !t.IsValueType && !typeof(Delegate).IsAssignableFrom(t))
                bases.Add(Format(t.BaseType));
            bases.AddRange(t.GetInterfaces().Select(i => Format(i)).OrderBy(s => s, StringComparer.Ordinal));
            if (bases.Count > 0 && !typeof(Delegate).IsAssignableFrom(t)) sb.Append(" : ").Append(string.Join(", ", bases));
            return sb.ToString();
        }

        private static string Access(MethodBase m) => m.IsPublic ? "public" : "protected";

        private static string Static(MethodBase m) => m.IsStatic ? " static" : string.Empty;

        private static string MethodSignature(MethodInfo m)
        {
            var sb = new StringBuilder();
            sb.Append(Access(m));
            if (m.IsStatic) sb.Append(" static");
            else if (m.IsAbstract) sb.Append(" abstract");
            else if (m.IsVirtual && !m.IsFinal) sb.Append(" virtual");
            sb.Append(' ').Append(Format(m.ReturnType)).Append(' ').Append(m.Name);
            if (m.IsGenericMethodDefinition)
            {
                sb.Append('<').Append(string.Join(", ", m.GetGenericArguments().Select(a => a.Name))).Append('>');
            }
            sb.Append('(').Append(Params(m.GetParameters(), IsExtension(m))).Append(')');
            foreach (var constraint in Constraints(m)) sb.Append(' ').Append(constraint);
            return sb.ToString();
        }

        private static IEnumerable<string> Constraints(MethodInfo m)
        {
            if (!m.IsGenericMethodDefinition) yield break;
            foreach (var a in m.GetGenericArguments())
            {
                var parts = new List<string>();
                var attrs = a.GenericParameterAttributes;
                if ((attrs & GenericParameterAttributes.ReferenceTypeConstraint) != 0) parts.Add("class");
                if ((attrs & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) parts.Add("struct");
                parts.AddRange(a.GetGenericParameterConstraints()
                    .Where(c => c != typeof(ValueType))
                    .Select(c => Format(c)).OrderBy(s => s, StringComparer.Ordinal));
                if ((attrs & GenericParameterAttributes.DefaultConstructorConstraint) != 0
                    && (attrs & GenericParameterAttributes.NotNullableValueTypeConstraint) == 0) parts.Add("new()");
                if (parts.Count > 0) yield return $"where {a.Name} : {string.Join(", ", parts)}";
            }
        }

        private static string PropertySignature(PropertyInfo p)
        {
            var accessor = p.GetMethod ?? p.SetMethod;
            var sb = new StringBuilder();
            sb.Append(Access(accessor)).Append(Static(accessor)).Append(' ').Append(Format(p.PropertyType)).Append(' ');
            var index = p.GetIndexParameters();
            sb.Append(index.Length > 0 ? $"this[{Params(index)}]" : p.Name);
            sb.Append(" {");
            if (p.GetMethod != null && IsExposed(p.GetMethod)) sb.Append(p.GetMethod.IsPublic == accessor.IsPublic ? " get;" : " protected get;");
            if (p.SetMethod != null && IsExposed(p.SetMethod)) sb.Append(p.SetMethod.IsPublic == accessor.IsPublic ? " set;" : " protected set;");
            sb.Append(" }");
            return sb.ToString();
        }

        private static string FieldSignature(FieldInfo f)
        {
            var sb = new StringBuilder();
            sb.Append(f.IsPublic ? "public" : "protected");
            if (f.IsLiteral) sb.Append(" const");
            else
            {
                if (f.IsStatic) sb.Append(" static");
                if (f.IsInitOnly) sb.Append(" readonly");
            }
            sb.Append(' ').Append(Format(f.FieldType)).Append(' ').Append(f.Name);
            if (f.IsLiteral && !f.DeclaringType.IsEnum)
            {
                sb.Append(" = ").Append(Literal(f.GetRawConstantValue()));
            }
            else if (f.IsLiteral)
            {
                sb.Append(" = ").Append(Convert.ToString(f.GetRawConstantValue(), System.Globalization.CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        private static string Params(ParameterInfo[] ps, bool firstIsThis = false)
        {
            return string.Join(", ", ps.Select((p, i) =>
            {
                var sb = new StringBuilder();
                if (i == 0 && firstIsThis) sb.Append("this ");
                if (p.GetCustomAttributes(typeof(ParamArrayAttribute), false).Length > 0) sb.Append("params ");
                if (p.IsOut) sb.Append("out ");
                else if (p.ParameterType.IsByRef) sb.Append(p.IsIn ? "in " : "ref ");
                sb.Append(Format(p.ParameterType)).Append(' ').Append(p.Name);
                if (p.HasDefaultValue) sb.Append(" = ").Append(Literal(p.DefaultValue));
                return sb.ToString();
            }));
        }

        private static string Literal(object value)
        {
            switch (value)
            {
                case null: return "null";
                case string s: return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
                case bool b: return b ? "true" : "false";
                case char c: return "'" + c + "'";
                case IFormattable f: return f.ToString(null, System.Globalization.CultureInfo.InvariantCulture);
                default: return value.ToString();
            }
        }

        private static readonly Dictionary<Type, string> Keywords = new Dictionary<Type, string>
        {
            [typeof(void)] = "void", [typeof(bool)] = "bool", [typeof(byte)] = "byte", [typeof(sbyte)] = "sbyte",
            [typeof(short)] = "short", [typeof(ushort)] = "ushort", [typeof(int)] = "int", [typeof(uint)] = "uint",
            [typeof(long)] = "long", [typeof(ulong)] = "ulong", [typeof(float)] = "float", [typeof(double)] = "double",
            [typeof(decimal)] = "decimal", [typeof(char)] = "char", [typeof(string)] = "string", [typeof(object)] = "object"
        };

        public static string Format(Type t, bool withNamespace = true)
        {
            if (Keywords.TryGetValue(t, out var kw)) return kw;
            if (t.IsByRef) return Format(t.GetElementType(), withNamespace);
            if (t.IsArray) return Format(t.GetElementType(), withNamespace) + "[" + new string(',', t.GetArrayRank() - 1) + "]";
            if (t.IsGenericParameter) return t.Name;
            var nullable = Nullable.GetUnderlyingType(t);
            if (nullable != null) return Format(nullable, withNamespace) + "?";

            var name = t.IsNested ? Format(t.DeclaringType, withNamespace) + "." + Strip(t.Name)
                                  : (withNamespace && !string.IsNullOrEmpty(t.Namespace) ? t.Namespace + "." : string.Empty) + Strip(t.Name);
            if (t.IsGenericType)
            {
                var args = t.GetGenericArguments();
                var own = t.IsNested && t.DeclaringType.IsGenericType ? args.Skip(t.DeclaringType.GetGenericArguments().Length) : args;
                var list = own.ToList();
                if (list.Count > 0) name += "<" + string.Join(", ", list.Select(a => Format(a, withNamespace))) + ">";
            }
            return name;
        }

        private static string Strip(string name)
        {
            var i = name.IndexOf('`');
            return i < 0 ? name : name.Substring(0, i);
        }
    }
}
