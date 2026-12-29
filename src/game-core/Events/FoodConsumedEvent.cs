using System;

namespace GameCore.Events
{
    public class FoodConsumedEvent : IWorldEvent
    {
        public Guid ConsumerId { get; }
        public Guid FoodEntityId { get; }
        public Guid? ProviderId { get; }
        public int Quantity { get; }

        public FoodConsumedEvent(Guid consumerId, Guid foodEntityId, int quantity, Guid? providerId = null)
        {
            if (consumerId == Guid.Empty) throw new ArgumentException("Consumer ID must be valid",nameof(consumerId));
            if (foodEntityId == Guid.Empty) throw new ArgumentException("Food ID must be valid",nameof(foodEntityId));
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive",nameof(quantity));
            if (providerId == Guid.Empty) throw new ArgumentException("Provider ID must be valid",nameof(providerId)); 
            ConsumerId = consumerId;
            FoodEntityId = foodEntityId;
            Quantity = quantity;
            ProviderId = providerId;
        }
    }
}