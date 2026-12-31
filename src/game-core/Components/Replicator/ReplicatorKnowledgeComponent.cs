using System;
using System.Collections.Generic;
using GameCore.Enums;

namespace GameCore.Components.Replicator
{
    public class ReplicatorKnowledgeComponent : Component
    {
        private List<LearnedPattern> _patterns = new();
        public IReadOnlyList<LearnedPattern> Patterns => _patterns.AsReadOnly();
        public int LearnedPatternsCount => _patterns.Count;

        public ReplicatorKnowledgeComponent() : base()
        {
        }

        public ReplicatorKnowledgeComponent(Guid id, IEnumerable<LearnedPattern> patterns) : base(id)
        {
            if (patterns == null)
                throw new ArgumentNullException(nameof(patterns));

            foreach (var pattern in patterns)
            {
                if (!_patterns.Contains(pattern))
                    _patterns.Add(pattern);
            }
        }

        public bool KnowsPattern(LearnedPattern pattern) => _patterns.Contains(pattern);
        public bool LearnPattern(LearnedPattern pattern)
        {
            if (!_patterns.Contains(pattern))
            {
                _patterns.Add(pattern);
                return true;
            }
            return false;
        }
    }
}
