using System;

namespace GameCore.Components
{   
    /// <summary>
    /// Componente que maneja el hambre de la entidad.
    /// </summary>
    public class HungerComponent : Component
    {
        /// <summary>
        /// Nivel máximo de saciedad.
        /// </summary>
        public float MaxSatiety { get; }
        /// <summary>
        /// Nivel actual de saciedad.
        /// </summary>
        public float Satiety { get; private set; }
        /// <summary>
        /// Tasa de decaimiento del hambre.
        /// </summary>
        public float DecayRate {get; private set; }
        /// <summary>
        /// Proporción de saciedad.
        /// </summary>
        public float SatietyRatio => Satiety / MaxSatiety;
        /// <summary>
        /// Indica si la entidad está hambrienta.
        /// </summary>
        public bool IsStarving => Satiety <= 0;

        public HungerComponent(float maxSatiety, float decayRate, Guid? id = null)
            : this(maxSatiety, decayRate, maxSatiety, id)
        {
        }

        public HungerComponent(float maxSatiety, float decayRate, float satiety, Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            if(maxSatiety <= 0 || !double.IsFinite(maxSatiety))
                throw new ArgumentException("MaxSatiety must be positive and finite");
            if(decayRate < 0 || !double.IsFinite(decayRate))
                throw new ArgumentException("DecayRate must be non-negative and finite");
            if(satiety < 0 || satiety > maxSatiety || !float.IsFinite(satiety))
                throw new ArgumentException("Satiety must be between zero and MaxSatiety and finite");

            MaxSatiety = maxSatiety;
            Satiety = satiety;
            DecayRate = decayRate;
        }

        /// <summary>
        /// Consume saciedad según el tiempo.
        /// </summary>
        public void ConsumeSatiety(double deltaTime)
        {
            if(deltaTime > 0 && double.IsFinite(deltaTime) && DecayRate > 0)
                Satiety = (float)Math.Max(0, Satiety - (float)(DecayRate * deltaTime));
        }

        /// <summary>
        /// Alimenta a la entidad.
        /// </summary>
        public void Feed(float amount)
        {
            if(amount > 0 && double.IsFinite(amount))
                Satiety = Math.Min(MaxSatiety, Satiety + amount);
        }
    }
}