using GameCore.Validation;

namespace GameCore.Combat
{
    /// <summary>
    /// Atributos de combate. No se modifican por partes: un cambio crea un grupo nuevo.
    /// Se compara por contenido.
    /// </summary>
    public sealed record CombatAttributes
    {
        public CombatAttributes(int? currentHealth, int? maxHealth, int? attack, int? defense, int? speed)
        {
            // La vida máxima va primero porque limita la vida actual.
            MaxHealth = Guard.InRange(Guard.Required(maxHealth, "vida máxima"), "vida máxima", min: 1);
            CurrentHealth = Guard.InRange(Guard.Required(currentHealth, "vida actual"), "vida actual", min: 0, max: MaxHealth);
            Attack = Guard.InRange(Guard.Required(attack, "ataque"), "ataque", min: 0);
            Defense = Guard.InRange(Guard.Required(defense, "defensa"), "defensa", min: 0);
            Speed = Guard.InRange(Guard.Required(speed, "velocidad"), "velocidad", min: 0);
        }

        public int CurrentHealth { get; }

        public int MaxHealth { get; }

        public int Attack { get; }

        public int Defense { get; }

        public int Speed { get; }
    }
}
