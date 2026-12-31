using System.Collections.Generic;
using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class TamingComponentMapper : AbstractComponentMapper<TamingComponent, TamingComponentSnapshot>
    {
        public override TamingComponent FromSnapshot(TamingComponentSnapshot snapshot)
        {
            return new TamingComponent(snapshot.Id, snapshot.TamerId, snapshot.Trust)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override TamingComponentSnapshot ToSnapshot(TamingComponent component)
        {
            return new TamingComponentSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                TamerId = component.TamerId,
                Trust = new Dictionary<System.Guid, float>(component.Trust)
            };
        }
    }
}
