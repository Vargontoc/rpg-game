using GameCore.Components;
using GameCore.Persistence.Snapshots.Components.Generic;

namespace GameCore.Persistence.Mapper.Impl.Generic
{
    public class MovementComponentMapper : AbstractComponentMapper<MovementComponent, MovementComponentSnapshot>
    {
        public override MovementComponent FromSnapshot(MovementComponentSnapshot snapshot)
        {
            return new MovementComponent(snapshot.Speed, snapshot.Id)
                            {
                                Enabled = snapshot.Enabled
                            };
        }

        public override MovementComponentSnapshot ToSnapshot(MovementComponent component)
        {
            return new()
            {
                Speed = component.Speed,
                Id = component.Id,
                Enabled = component.Enabled
            };
        }
    }
}