using System.Linq;
using NUnit.Framework;

namespace Common.ArchitectureTests
{
    /// <summary>
    /// Guards the guards: proves the dependency checks see real dependencies, so a rule can never pass just because it matched nothing.
    /// </summary>
    [TestFixture]
    public class RuleEngineTests
    {
        [Test]
        public void The_architecture_model_contains_the_library()
        {
            var types = ArchitectureRules.Architecture.Types.Where(t => t.Assembly?.Name == "Common").ToList();
            Assert.That(types.Count, Is.GreaterThan(40), "ArchUnitNET did not load the library types");
        }

        [Test]
        public void Dependency_check_finds_a_known_dependency()
        {
            // RootModel uses Common.Constants. If this returns nothing, ARCH-001 and ARCH-002 would pass vacuously.
            var found = ArchitectureRules.DependenciesBetween(t => t.FullName == "Common.Models.RootModel", t => t.FullName == "Common.Constants").ToList();
            Assert.That(found, Is.EqualTo(new[] { "Common.Models.RootModel depends on Common.Constants" }));
        }

        [Test]
        public void Namespace_matching_is_exact_and_library_only()
        {
            // UpdateResult<T> uses the framework's System.Linq, which must not be mistaken for the library's own System.Linq module.
            var frameworkLinq = ArchitectureRules.DependenciesBetween(t => t.FullName == "Common.Models.UpdateResult`1",
                t => ArchitectureRules.InNamespaces(t, new[] { "System.Linq" }));
            Assert.That(frameworkLinq, Is.Empty);

            // Backpack depends on the library's own Common.Models module, which must be matched.
            var models = ArchitectureRules.DependenciesBetween(t => t.FullName == "Common.Backpack",
                t => ArchitectureRules.InNamespaces(t, new[] { "Common.Models" }));
            Assert.That(models, Is.Not.Empty);
        }

        [Test]
        public void Data_namespaces_exist_and_are_not_empty()
        {
            foreach (var ns in new[] { "Common.Models", "Common.Enums" })
                Assert.That(ArchitectureRules.Architecture.Types.Any(t => ArchitectureRules.InNamespaces(t, new[] { ns })), Is.True, ns + " has no types, ARCH-001 would be vacuous");
        }
    }
}
