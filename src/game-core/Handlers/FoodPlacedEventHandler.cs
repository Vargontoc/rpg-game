using System.Collections.Generic;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Map;

namespace GameCore.Handlers
{
    public class FoodPlacedEventHandler : IWorldEventHandler
    {
        private const float DefaultReactionRadius = 1f;

        private readonly float _reactionRadius;
        private readonly List<Entity> _candidates = new();

        public FoodPlacedEventHandler(float reactionRadius = DefaultReactionRadius)
        {
            if (!float.IsFinite(reactionRadius) || reactionRadius < 0f)
            {
                throw new System.ArgumentException(
                    "Reaction radius must be non-negative and finite",
                    nameof(reactionRadius));
            }

            _reactionRadius = reactionRadius;
        }

        public void Handle(World world, IWorldEvent e)
        {
            if (world == null || e is not FoodPlacedEvent foodPlacedEvent)
            {
                return;
            }

            world.CollectEntitiesInRadius(
                foodPlacedEvent.Position,
                _reactionRadius,
                foodPlacedEvent.Source,
                _candidates);

            for (int i = 0; i < _candidates.Count; i++)
            {
                var candidate = _candidates[i];
                if (!HasEnabledHungerComponent(candidate))
                {
                    continue;
                }

                candidate.Transform.LookAtHorizontal(foodPlacedEvent.Position);
            }
        }

        private static bool HasEnabledHungerComponent(Entity entity)
        {
            var hungerComponents = entity.GetComponents(typeof(HungerComponent));
            for (int i = 0; i < hungerComponents.Count; i++)
            {
                if (((HungerComponent)hungerComponents[i]).Enabled)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
