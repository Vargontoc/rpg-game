using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class HealthComponentMapper : AbstractComponentMapper<HealthComponent, HealthComponentSnapshot>
    {
        public override HealthComponent FromSnapshot(HealthComponentSnapshot snapshot)
        {
            return new HealthComponent(snapshot.MaxHealth, snapshot.Health, snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override HealthComponentSnapshot ToSnapshot(HealthComponent component)
        {
            return new HealthComponentSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                MaxHealth = component.MaxHealth,
                Health = component.Health
            };
        }
    }
}
