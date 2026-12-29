using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;

namespace GameCore.Systems
{
    public sealed class TamingSystem : IWorldEventHandler
    {
        private const float TrustPerFoodUnit = 20;

        public void Handle(World world, IWorldEvent e)
        {
            if (world == null || e is not FoodConsumedEvent foodConsumed)
            {
                return;
            }

            // El alimento silvestre no tiene proveedor y no aumenta la confianza.
            if (!foodConsumed.ProviderId.HasValue)
            {
                return;
            }

            var providerId = foodConsumed.ProviderId.Value;
            if (providerId == Guid.Empty ||
                !world.TryGetEntity(providerId, out var provider) ||
                provider == null ||
                !provider.Active)
            {
                return;
            }

            if (!world.TryGetEntity(foodConsumed.ConsumerId, out var consumer) ||
                consumer == null ||
                !consumer.Active ||
                consumer.Id == providerId)
            {
                return;
            }

            var taming = GetEnabledTamingComponent(consumer);
            if (taming == null || taming.IsTamed)
            {
                return;
            }

            taming.IncreaseTrust(providerId, foodConsumed.Quantity * TrustPerFoodUnit);

            if (taming.TryTame(providerId))
            {
                world.Events.Publish(new CreatureTamedEvent(consumer.Id, providerId));
            }
        }

        private static TamingComponent? GetEnabledTamingComponent(Entity creature)
        {
            var components = creature.GetComponents<TamingComponent>();
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Enabled)
                {
                    return components[i];
                }
            }

            return null;
        }
    }
}
