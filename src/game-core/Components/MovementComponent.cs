using System;
using GameCore.Mathematics;

namespace GameCore.Components
{
    public class MovementComponent : Component
    {
        public float Speed { get; private set; }
        public MovementComponent(float speed) {
            if(!float.IsFinite(speed) || speed < 0) throw new ArgumentException("Speed must be positive");

            Speed = speed;
        }

        public void Move(Vector3  direction, double delta) {
            if(!float.IsFinite((float)delta) || delta < 0) throw new ArgumentException("Delta must be positive");
            if(Owner == null)
                throw new InvalidOperationException("Owner is not set");
            
            Owner.Transform.Translate(direction.Normalized * (float)(Speed * delta));
        }
    }
}
