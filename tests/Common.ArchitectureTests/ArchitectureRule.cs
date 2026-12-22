using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.ArchitectureTests
{
    /// <summary>
    /// A named, documented architecture rule. <see cref="Evaluate"/> returns one string per violation.
    /// Violations listed in <see cref="KnownViolations"/> are accepted debt: they are reported, but do not fail
    /// the build. The list can only shrink: a listed violation that no longer occurs also fails the rule,
    /// so fixing debt forces the exception to be deleted.
    /// </summary>
    public sealed class ArchitectureRule
    {
        public ArchitectureRule(string id, string title, string rationale, Func<IEnumerable<string>> evaluate, params string[] knownViolations)
        {
            Id = id;
            Title = title;
            Rationale = rationale;
            Evaluate = evaluate;
            KnownViolations = knownViolations;
        }

        public string Id { get; }
        public string Title { get; }
        public string Rationale { get; }
        public Func<IEnumerable<string>> Evaluate { get; }
        public IReadOnlyList<string> KnownViolations { get; }

        public RuleResult Run()
        {
            var found = Evaluate().Distinct(StringComparer.Ordinal).OrderBy(s => s, StringComparer.Ordinal).ToList();
            var accepted = found.Where(v => KnownViolations.Contains(v)).ToList();
            var fresh = found.Except(accepted).ToList();
            var stale = KnownViolations.Except(found).OrderBy(s => s, StringComparer.Ordinal).ToList();
            return new RuleResult(this, fresh, accepted, stale);
        }
    }

    public sealed class RuleResult
    {
        public RuleResult(ArchitectureRule rule, IReadOnlyList<string> newViolations, IReadOnlyList<string> acceptedViolations, IReadOnlyList<string> staleExceptions)
        {
            Rule = rule;
            NewViolations = newViolations;
            AcceptedViolations = acceptedViolations;
            StaleExceptions = staleExceptions;
        }

        public ArchitectureRule Rule { get; }
        public IReadOnlyList<string> NewViolations { get; }
        public IReadOnlyList<string> AcceptedViolations { get; }
        public IReadOnlyList<string> StaleExceptions { get; }
        public bool Passed => NewViolations.Count == 0 && StaleExceptions.Count == 0;

        public string Status => !Passed ? "FAIL" : AcceptedViolations.Count > 0 ? "PASS (known debt)" : "PASS";

        public string FailureMessage()
        {
            var lines = new List<string> { $"{Rule.Id} {Rule.Title}" };
            lines.AddRange(NewViolations.Select(v => "  violation: " + v));
            lines.AddRange(StaleExceptions.Select(v => "  stale exception (fixed, remove it from the rule): " + v));
            return string.Join(Environment.NewLine, lines);
        }
    }
}
