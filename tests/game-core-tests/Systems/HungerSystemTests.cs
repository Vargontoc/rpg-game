using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Systems;
using Xunit;

namespace GameCore.Tests.Systems
{
    public class HungerSystemTests
    {
        [Fact]
        public void Satiety_Reaches_Zero_At_20_Seconds()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());

            var entity = new Entity("criatura");
            var hunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            entity.AddComponent(hunger);
            world.AddEntity(entity);

            for (int i = 0; i < 20; i++)
            {
                simulation.Update(1.0);
            }

            Assert.Equal(0f, hunger.Satiety);
            Assert.True(hunger.IsStarving);
        }

        [Fact]
        public void Satiety_Never_Becomes_Negative()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());

            var entity = new Entity("criatura");
            var hunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            entity.AddComponent(hunger);
            world.AddEntity(entity);

            for (int i = 0; i < 50; i++)
            {
                simulation.Update(1.0);
                Assert.True(hunger.Satiety >= 0f);
            }

            Assert.Equal(0f, hunger.Satiety);
        }

        [Fact]
        public void Inactive_Entity_Does_Not_Lose_Satiety()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());

            var entity = new Entity("inactiva", active: false);
            var hunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            entity.AddComponent(hunger);
            world.AddEntity(entity);

            simulation.Update(5.0);

            Assert.Equal(100f, hunger.Satiety);
        }

        [Fact]
        public void Entity_Without_HungerComponent_Does_Not_Throw()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());

            world.AddEntity(new Entity("sin-hambre"));

            var exception = Record.Exception(() => simulation.Update(1.0));

            Assert.Null(exception);
        }

        [Fact]
        public void Feeding_Creature_Restores_Satiety()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());

            var creature = new Entity("criatura");
            var hunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            creature.AddComponent(hunger);
            world.AddEntity(creature);

            simulation.Update(10.0);
            Assert.Equal(50f, hunger.Satiety);

            hunger.Feed(20f);

            Assert.Equal(70f, hunger.Satiety);
        }

        [Fact]
        public void Ten_Updates_Of_0_1_Seconds_Approximately_Equal_One_Update_Of_1_Second()
        {
            var oneStepWorld = new World();
            var oneStepSimulation = new Simulation(oneStepWorld);
            oneStepSimulation.AddSystem(new HungerSystem());

            var oneStepEntity = new Entity("una-actualizacion");
            var oneStepHunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            oneStepEntity.AddComponent(oneStepHunger);
            oneStepWorld.AddEntity(oneStepEntity);

            var tenStepsWorld = new World();
            var tenStepsSimulation = new Simulation(tenStepsWorld);
            tenStepsSimulation.AddSystem(new HungerSystem());

            var tenStepsEntity = new Entity("diez-actualizaciones");
            var tenStepsHunger = new HungerComponent(maxSatiety: 100f, decayRate: 5f);
            tenStepsEntity.AddComponent(tenStepsHunger);
            tenStepsWorld.AddEntity(tenStepsEntity);

            oneStepSimulation.Update(1.0);
            for (int i = 0; i < 10; i++)
            {
                tenStepsSimulation.Update(0.1);
            }

            Assert.InRange(Math.Abs(oneStepHunger.Satiety - tenStepsHunger.Satiety), 0f, 0.001f);
        }
    }
}
