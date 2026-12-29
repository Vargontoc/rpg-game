using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Map;
using GameCore.Mathematics;

namespace GameCore.Actions
{
    public class PlaceFoodAction
    {
        private const string FoodType = "Food";
        private const float DefaultMinimumDistance = 1f;

        private readonly float _minimumDistance;

        public PlaceFoodAction(float minimumDistance = DefaultMinimumDistance)
        {
            if (!float.IsFinite(minimumDistance) || minimumDistance < 0f)
            {
                throw new ArgumentException("Minimum distance must be non-negative and finite", nameof(minimumDistance));
            }

            _minimumDistance = minimumDistance;
        }

        public bool TryExecute(World world, Guid source, Vector3 position, int quantity, out Entity? food)
        {
            food = null;

            if (world == null)
            {
                return false;
            }

            if (!world.TryGetEntity(source, out var entity) || !entity.Active)
            {
                return false;
            }

            if (quantity <= 0)
            {
                return false;
            }

            if (!Vector3.IsFinite(position))
            {
                return false;
            }

            foreach (var existing in world.GetEntitiesInRadius(position, _minimumDistance))
            {
                return false;
            }

            var newFood = new Entity("Food", true, position);
            newFood.AddComponent(new ResourceComponent(FoodType, quantity));
            newFood.AddComponent(new FoodOfferingComponent(entity.Id));
            
            if (!world.AddEntity(newFood))
            {
                return false;
            }

            food = newFood;
            world.Events.Publish(new FoodPlacedEvent(entity.Id, newFood.Id, position));
            return true;
        }
    }
}
