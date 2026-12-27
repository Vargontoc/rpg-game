using GameCore.Components;
using GameCore.Map;

namespace GameCore.Systems
{
    public class HungerSystem : ISimulationSystem
    {
        public void Update(World world, double deltaTime)
        {
            foreach(var e in world.GetEntitiesWith<HungerComponent>())
                if(e.Active)
                {
                    var h = e.GetComponents<HungerComponent>();
                    foreach(var c in h)
                        if(c.Enabled)
                            c.ConsumeSatiety(deltaTime);
                }
        }
    }
}
