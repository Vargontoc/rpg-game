using GameCore.Validation;

namespace GameCore.Players
{
    /// <summary>
    /// Atributos del jugador. No se modifican por partes: un cambio crea un grupo nuevo.
    /// Se compara por contenido.
    /// </summary>
    public sealed record PlayerAttributes
    {
        public PlayerAttributes(
            int? currentHealth,
            int? maxHealth,
            int? currentStamina,
            int? maxStamina,
            int? hunger,
            int? thirst,
            int? fatigue,
            int? strength)
        {
            // Cada máximo va antes que su valor actual porque lo limita.
            MaxHealth = Guard.InRange(Guard.Required(maxHealth, "vida máxima"), "vida máxima", min: 1);
            CurrentHealth = Guard.InRange(Guard.Required(currentHealth, "vida actual"), "vida actual", min: 0, max: MaxHealth);
            MaxStamina = Guard.InRange(Guard.Required(maxStamina, "resistencia máxima"), "resistencia máxima", min: 1);
            CurrentStamina = Guard.InRange(Guard.Required(currentStamina, "resistencia actual"), "resistencia actual", min: 0, max: MaxStamina);
            Hunger = Guard.InRange(Guard.Required(hunger, "hambre"), "hambre", min: 0, max: 100);
            Thirst = Guard.InRange(Guard.Required(thirst, "sed"), "sed", min: 0, max: 100);
            Fatigue = Guard.InRange(Guard.Required(fatigue, "cansancio"), "cansancio", min: 0, max: 100);
            Strength = Guard.InRange(Guard.Required(strength, "fuerza"), "fuerza", min: 0);
        }

        public int CurrentHealth { get; }

        public int MaxHealth { get; }

        /// <summary>Resistencia: energía para realizar esfuerzos.</summary>
        public int CurrentStamina { get; }

        public int MaxStamina { get; }

        /// <summary>De 0 (sin necesidad) a 100 (necesidad máxima).</summary>
        public int Hunger { get; }

        /// <summary>De 0 (sin necesidad) a 100 (necesidad máxima).</summary>
        public int Thirst { get; }

        /// <summary>De 0 (sin necesidad) a 100 (necesidad máxima).</summary>
        public int Fatigue { get; }

        /// <summary>Peso total que puede llevar.</summary>
        public int Strength { get; }
    }
}
