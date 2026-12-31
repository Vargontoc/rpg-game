using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class ResourceComponentMapper : AbstractComponentMapper<ResourceComponent, ResourceComponentSnapshot>
    {
        public override ResourceComponent FromSnapshot(ResourceComponentSnapshot snapshot)
        {
            return new ResourceComponent(snapshot.ResourceType, snapshot.Quantity, snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override ResourceComponentSnapshot ToSnapshot(ResourceComponent component)
        {
            return new ResourceComponentSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                ResourceType = component.ResourceType,
                Quantity = component.Quantity
            };
        }
    }
}
