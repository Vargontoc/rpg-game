using System;
using GameCore.Mathematics;

namespace GameCore.Events
{
    /// <summary>
    /// Evento de comida colocada.
    /// </summary>
    public sealed class FoodPlacedEvent : IWorldEvent
    {
        /// <summary>
        /// Entidad que generó el evento.
        /// </summary>
        public Guid Source { get; }

        /// <summary>
        /// Entidad de alimento.
        /// </summary>
        public Guid Food { get; }

        /// <summary>
        /// Posición del evento.
        /// </summary>
        public Vector3 Position { get; }

        public FoodPlacedEvent(Guid source, Guid food, Vector3 position)
        {
            if (source == Guid.Empty)
            {
                throw new ArgumentException("Source cannot be empty", nameof(source));
            }

            if (food == Guid.Empty)
            {
                throw new ArgumentException("Food cannot be empty", nameof(food));
            }

            Source = source;
            Food = food;
            Position = position;
        }
    }
}
