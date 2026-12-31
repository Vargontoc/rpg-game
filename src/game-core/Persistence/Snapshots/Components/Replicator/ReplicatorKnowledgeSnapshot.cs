using System.Collections.Generic;
using GameCore.Enums;

namespace GameCore.Persistence.Snapshots.Components.Replicator
{
    public class ReplicatorKnowledgeSnapshot : ComponentSnapshot
    {
        public List<LearnedPattern> Patterns { get; set; } = new();
    }
}
