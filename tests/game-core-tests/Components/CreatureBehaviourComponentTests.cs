using System;
using GameCore.Components;
using GameCore.Enums;
using GameCore.Mathematics;
using Xunit;

namespace GameCore.Tests.Components
{
    public class CreatureBehaviourComponentTests
    {
        [Fact]
        public void Constructor_InitialStateIsIdle()
        {
            var behaviour = new CreatureBehaviourComponent();

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
        }

        [Fact]
        public void Constructor_TargetIsNull()
        {
            var behaviour = new CreatureBehaviourComponent();

            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void Constructor_DesiredDirectionIsZero()
        {
            var behaviour = new CreatureBehaviourComponent();

            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Theory]
        [InlineData(CreatureState.Idle)]
        [InlineData(CreatureState.Wander)]
        [InlineData(CreatureState.SeekFood)]
        [InlineData(CreatureState.Eat)]
        [InlineData(CreatureState.Flee)]
        [InlineData(CreatureState.Moving)]
        public void ChangeState_UpdatesCurrentState(CreatureState state)
        {
            var behaviour = new CreatureBehaviourComponent();

            behaviour.ChangeState(state);

            Assert.Equal(state, behaviour.CurrentState);
        }

        [Fact]
        public void SetTarget_StoresTargetId()
        {
            var behaviour = new CreatureBehaviourComponent();
            var targetId = Guid.NewGuid();

            behaviour.SetTarget(targetId);

            Assert.Equal(targetId, behaviour.TargetId);
        }

        [Fact]
        public void ClearTarget_RemovesTargetId()
        {
            var behaviour = new CreatureBehaviourComponent();
            behaviour.SetTarget(Guid.NewGuid());

            behaviour.ClearTarget();

            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void SetDesiredDirection_StoresDirection()
        {
            var behaviour = new CreatureBehaviourComponent();
            var direction = new Vector3(1f, 0f, -1f);

            behaviour.SetDesiredDirection(direction);

            Assert.Equal(direction, behaviour.DesiredDirection);
        }

        [Fact]
        public void ClearDesiredDirection_ResetsToZero()
        {
            var behaviour = new CreatureBehaviourComponent();
            behaviour.SetDesiredDirection(new Vector3(1f, 0f, 1f));

            behaviour.ClearDesiredDirection();

            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }
    }
}
