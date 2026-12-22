using System;

namespace GameCore.Components
{
    public class ResourceComponent : Component
    {
        public string ResourceType { get; private set; }
        public int Quantity { get; private set; }
        public bool IsDepleted { get { return Quantity <= 0; } }

        public ResourceComponent(string type, int qty) {
            
            ResourceType = type;
            Quantity = qty;
        }

        public int Collect(int amt)
        {
            if(amt <= 0) throw new ArgumentException("Amount must be positive and non-zero");

            int collected = Math.Min(amt, Quantity);
            Quantity -= collected;
            return collected;
        }
    }
}