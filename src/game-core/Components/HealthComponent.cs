using System;

namespace GameCore.Components
{
    public class HealthComponent : Component
    {
        public int MaxHealth { get; private set; }
        public int Health { get; private set; }
        public bool IsAlive => Health > 0;

        public HealthComponent(int maxHealth, int health)
        {
            if(maxHealth <= 0) throw new ArgumentException("MaxHealth must be positive");
            if(health < 0) throw new ArgumentException("Health must be positive");
            if(health > maxHealth) throw new ArgumentException("Health cannot exceed MaxHealth");
            
            MaxHealth = maxHealth;
            Health = health;
        }

        public HealthComponent(int maxHealth): this(maxHealth, maxHealth) { }

        public void Heal(int amount) {
            if(amount < 0) throw new ArgumentException("Heal must be positive");
            if(IsAlive)
                Health = (int)Math.Min((long)Health + amount, MaxHealth);
        }

        public void TakeDamage(int amount) {
            if(amount < 0) throw new ArgumentException("Damage must be positive");

            if(IsAlive)
                Health = Math.Max(Health - amount, 0);
        }
    }
}