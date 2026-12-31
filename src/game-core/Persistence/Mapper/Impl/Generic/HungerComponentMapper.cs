using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class HungerComponentMapper : AbstractComponentMapper<HungerComponent, HungerComponentSnapshot>
    {
        public override HungerComponent FromSnapshot(HungerComponentSnapshot snapshot)
        {
            return new HungerComponent(
                snapshot.MaxSatiety,
                snapshot.DecayRate,
                snapshot.Satiety,
                snapshot.Id)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override HungerComponentSnapshot ToSnapshot(HungerComponent component)
        {
            return new HungerComponentSnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled,
                MaxSatiety = component.MaxSatiety,
                Satiety = component.Satiety,
                DecayRate = component.DecayRate
            };
        }
    }
}
