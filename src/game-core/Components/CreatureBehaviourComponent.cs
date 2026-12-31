using System;
using GameCore.Enums;
using GameCore.Mathematics;

namespace GameCore.Components
{

    public class CreatureBehaviourComponent : Component
    {
 

        /// <summary>
        /// Current state of the creature.
        /// </summary>
        public CreatureState CurrentState { get; private set; }
        /// <summary>
        /// Target creature ID.
        /// </summary>
        public Guid? TargetId { get; private set; }
        /// <summary>
        /// Desired movement direction.
        /// </summary>
        public Vector3 DesiredDirection { get; private set; }

        public double StateElapsedTime { get; private set; }

        public double EatingElapsedTime { get; private set; }

        public CreatureBehaviourComponent(Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            CurrentState = CreatureState.Idle;
            TargetId = null;
            DesiredDirection = Vector3.Zero;
        }


        public void ChangeState(CreatureState newState)
        {
            if(newState != CurrentState)
            {
                StateElapsedTime = 0;
                EatingElapsedTime = 0;
            }
            CurrentState = newState;
        }

        public void SetTarget(Guid? target)
        {
            TargetId = target;
        }

        public void ClearTarget()
        {
            TargetId = null;
        }

        public void SetDesiredDirection(Vector3 dir)
        {
            DesiredDirection = dir;
        }   

        public void ClearDesiredDirection()
        {
            DesiredDirection = Vector3.Zero;
        }

        public void AdvanceStateTime(double deltaTime)
        {
            if (deltaTime > 0 && double.IsFinite(deltaTime))
            {
                StateElapsedTime += deltaTime;
            }
        }

        public void AdvanceEatingTime(double deltaTime)
        {
            if (deltaTime > 0 && double.IsFinite(deltaTime))
            {
                EatingElapsedTime += deltaTime;
            }
        }

        public void ConsumeEatingTime(double interval)
        {
            EatingElapsedTime -= interval;
            if (EatingElapsedTime < 0)
            {
                EatingElapsedTime = 0;
            }
        }
    }
}
