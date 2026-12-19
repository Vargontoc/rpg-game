using System;
using GameCore.Creatures;
using GameCore.Players;
using GameCore.Validation;

namespace GameCore.Bonds
{
    /// <summary>
    /// Relación entre un jugador y una criatura concreta, con un valor de 0 a 100 y un estado de
    /// domesticación. Valor y estado cambian por separado y ninguno se deriva del otro.
    /// </summary>
    public sealed class Bond
    {
        private const string ValueName = "valor";
        private const string StateName = "estado";

        public Bond(Player? player, Creature? creature, int? value, DomesticationState? state)
        {
            Player = Guard.Required(player, "jugador");
            Creature = Guard.Required(creature, "criatura");
            ChangeValue(value);
            ChangeState(state);
        }

        public Player Player { get; }

        public Creature Creature { get; }

        public int Value { get; private set; }

        public DomesticationState State { get; private set; }

        /// <summary>Cambia el valor; si se rechaza, se conserva el previo.</summary>
        public void ChangeValue(int? value)
        {
            var newValue = Guard.Required(value, ValueName);

            Value = Guard.InRange(newValue, ValueName, min: 0, max: 100);
        }

        /// <summary>Cambia el estado; si se rechaza, se conserva el previo.</summary>
        public void ChangeState(DomesticationState? state)
        {
            var newState = Guard.Required(state, StateName);

            // Un enum admite cualquier entero: hay que descartar los valores no definidos.
            if (!Enum.IsDefined(typeof(DomesticationState), newState))
            {
                throw new DomainValidationException(StateName, "El dato 'estado' no es un estado de domesticación.");
            }

            State = newState;
        }
    }
}
