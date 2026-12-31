using System;

namespace GameCore.Components
{
    public class ResourceComponent : Component
    {
        public string ResourceType { get; private set; }
        public int Quantity { get; private set; }
        public bool IsDepleted { get { return Quantity <= 0; } }

        public ResourceComponent(string type, int qty, Guid? id = null) : base(id ?? Guid.NewGuid())
        {
            if(qty < 0) throw new ArgumentException("Quantity must be non-negative");
            if(string.IsNullOrEmpty(type)) throw new ArgumentException("Type must be non-empty");
            
            ResourceType = type;
            Quantity = qty;
        }

        public int Collect(int amt)
        {
            if(amt <= 0) throw new ArgumentException("Amount must be positive and non-zero");
            if(IsDepleted)
                return 0;

            int collected = Math.Min(amt, Quantity);
            Quantity -= collected;
            return collected;
        }
    }
}