using System;

namespace GameCore.Components
{
    public sealed class FoodOfferingComponent : Component
    {
        public Guid ProviderId { get;}

        public FoodOfferingComponent(Guid providerId)
        {
            if (providerId == Guid.Empty) throw new ArgumentException("Provider ID must be valid",nameof(providerId));
            ProviderId = providerId;
        }
    }
}