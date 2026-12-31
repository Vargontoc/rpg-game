using System;
using GameCore.Components;
using GameCore.Map;

namespace GameCore.Persistence.Validation.Impl
{
    public sealed class TamingWithExistingTamerValidator : IWorldRestoreValidator
    {
        public void Validate(World world)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));

            foreach (var entity in world.GetEntitiesWith<TamingComponent>())
            {
                var tamingComponents = entity.GetComponents<TamingComponent>();
                for (int i = 0; i < tamingComponents.Count; i++)
                {
                    var tamerId = tamingComponents[i].TamerId;
                    if (tamerId.HasValue && !world.TryGetEntity(tamerId.Value, out _))
                        throw new Exception("Invalid tamer");
                }
            }
        }
    }
}
