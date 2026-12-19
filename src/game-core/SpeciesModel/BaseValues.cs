using GameCore.Combat;

namespace GameCore.SpeciesModel
{
    /// <summary>
    /// Valores base de combate de una especie de fauna. Se compara por contenido.
    /// </summary>
    public sealed record BaseValues
    {
        public BaseValues(int? maxHealth, int? attack, int? defense, int? speed)
        {
            // Los límites son los de combate y solo los define CombatAttributes. Con la vida actual igual
            // a la máxima, que se valida primero, la vida actual nunca es el dato rechazado.
            var limits = new CombatAttributes(maxHealth, maxHealth, attack, defense, speed);

            MaxHealth = limits.MaxHealth;
            Attack = limits.Attack;
            Defense = limits.Defense;
            Speed = limits.Speed;
        }

        public int MaxHealth { get; }

        public int Attack { get; }

        public int Defense { get; }

        public int Speed { get; }
    }
}
