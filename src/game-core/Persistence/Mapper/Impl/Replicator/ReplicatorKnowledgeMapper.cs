using System.Collections.Generic;
using GameCore.Components.Replicator;
using GameCore.Enums;
using GameCore.Persistence.Snapshots.Components.Replicator;

namespace GameCore.Persistence.Mapper.Impl.Replicator
{
    public class ReplicatorKnowledgeMapper : AbstractComponentMapper<ReplicatorKnowledgeComponent, ReplicatorKnowledgeSnapshot>
    {
        public override ReplicatorKnowledgeComponent FromSnapshot(ReplicatorKnowledgeSnapshot snapshot)
        {
            return new ReplicatorKnowledgeComponent(snapshot.Id, snapshot.Patterns)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override ReplicatorKnowledgeSnapshot ToSnapshot(ReplicatorKnowledgeComponent component)
        {
            return new ReplicatorKnowledgeSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                Patterns = new List<LearnedPattern>(component.Patterns)
            };
        }
    }
}
