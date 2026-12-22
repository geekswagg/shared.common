using System.Collections.Generic;
using System.Linq;
using Common.Contract;
using NUnit.Framework;

namespace Common.ArchitectureTests
{
    [TestFixture]
    public class ArchitectureTests
    {
        private static readonly List<RuleResult> Results = new List<RuleResult>();
        private static readonly object Gate = new object();
        private static List<string> _staleContract = new List<string>();
        private static string _fingerprint = string.Empty;

        public static IEnumerable<TestCaseData> Rules() =>
            ArchitectureRules.All.Select(r => new TestCaseData(r).SetName(r.Id + " " + r.Title));

        [TestCaseSource(nameof(Rules))]
        public void Architecture_rule_holds(ArchitectureRule rule)
        {
            var result = rule.Run();
            lock (Gate) Results.Add(result);
            Assert.That(result.Passed, result.FailureMessage);
        }

        [Test]
        public void Committed_contract_matches_the_compiled_api()
        {
            var catalog = new ContractCatalog(ArchitectureRules.Library);
            var outputs = catalog.Render();
            _fingerprint = ContractCatalog.Sha(outputs[ContractCatalog.ApiPath]);
            _staleContract = ContractCheck.Compare(RepoRoot.Find(), outputs);
            Assert.That(_staleContract, Is.Empty,
                "The public API no longer matches contracts/. If the change is intended run: dotnet run --project tools/Common.Contract -- generate");
        }

        [OneTimeTearDown]
        public void Publish()
        {
            if (string.IsNullOrEmpty(_fingerprint))
            {
                var catalog = new ContractCatalog(ArchitectureRules.Library);
                _fingerprint = ContractCatalog.Sha(catalog.Render()[ContractCatalog.ApiPath]);
            }
            var ordered = Results.OrderBy(r => r.Rule.Id, System.StringComparer.Ordinal).ToList();
            ArchitectureReport.Write(ordered, _staleContract, _fingerprint);
        }
    }
}
