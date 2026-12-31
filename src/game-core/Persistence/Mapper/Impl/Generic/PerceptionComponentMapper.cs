using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class PerceptionComponentMapper : AbstractComponentMapper<PerceptionComponent, PerceptionComponentSnapshot>
    {
        public override PerceptionComponent FromSnapshot(PerceptionComponentSnapshot snapshot)
        {
            return new PerceptionComponent(snapshot.DetectionRadius, snapshot.FieldOfView, snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override PerceptionComponentSnapshot ToSnapshot(PerceptionComponent component)
        {
            return new PerceptionComponentSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                DetectionRadius = component.DetectionRadius,
                FieldOfView = component.FieldOfView
            };
        }
    }
}
