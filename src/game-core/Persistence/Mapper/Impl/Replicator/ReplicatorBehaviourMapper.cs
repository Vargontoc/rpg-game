using GameCore.Components.Replicator;
using GameCore.Persistence.Snapshots.Components.Replicator;

namespace GameCore.Persistence.Mapper.Impl.Replicator
{
    public class ReplicatorBehaviourMapper : AbstractComponentMapper<ReplicatorBehaviourComponent, ReplicatorBehaviourSnapshot>
    {
        public override ReplicatorBehaviourComponent FromSnapshot(ReplicatorBehaviourSnapshot snapshot)
        {
            return new ReplicatorBehaviourComponent(snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override ReplicatorBehaviourSnapshot ToSnapshot(ReplicatorBehaviourComponent component)
        {
            return new ReplicatorBehaviourSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled
            };
        }
    }
}
