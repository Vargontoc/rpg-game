using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class CreatureBehaviourMapper : AbstractComponentMapper<CreatureBehaviourComponent, CreatureBehaviourSnapshot>
    {
        public override CreatureBehaviourComponent FromSnapshot(CreatureBehaviourSnapshot snapshot)
        {
            return new CreatureBehaviourComponent(snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override CreatureBehaviourSnapshot ToSnapshot(CreatureBehaviourComponent component)
        {
            return new CreatureBehaviourSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled
            };
        }
    }
}
