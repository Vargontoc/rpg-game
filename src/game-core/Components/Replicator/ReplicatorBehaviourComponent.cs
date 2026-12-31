using System;
using GameCore.Enums;

namespace GameCore.Components.Replicator
{
    public class ReplicatorBehaviourComponent : Component
    {
        public ReplicatorState CurrentState { get; private set; }
        public Guid? Target { get; private set; }
        public double StateElapsedTime { get; private set; }
        public Guid? OfferedFoodId { get; private set; }
        public ReplicatorBehaviourComponent(Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            CurrentState = ReplicatorState.Observing;
            Target = null;
            StateElapsedTime = 0;
            OfferedFoodId = null;
        }

        public void ChangeState(ReplicatorState newState)
        {
            if (CurrentState == newState) return;
            
            CurrentState = newState;
            StateElapsedTime = 0;
        }

        public void SetTarget(Guid? target)
        {
            Target = target;
        }

        public void ClearTarget()
        {
            Target = null;
        }

        public void SetOfferedFood(Guid? food)
        {
            OfferedFoodId = food;
        }

        public void ClearOfferedFood()
        {
            OfferedFoodId = null;
        }

        public void AdvanceStateTime(double delta)
        {
            if(delta > 0 && double.IsFinite(delta))
                StateElapsedTime += delta;
        }


    }
}