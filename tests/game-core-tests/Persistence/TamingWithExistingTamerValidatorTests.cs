using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Persistence.Validation.Impl;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class TamingWithExistingTamerValidatorTests
    {
        [Fact]
        public void Validate_UntamedCreature_DoesNotThrow()
        {
            var world = new World();
            var creature = new Entity("creature");
            creature.AddComponent(new TamingComponent());
            world.AddEntity(creature);

            var validator = new TamingWithExistingTamerValidator();

            validator.Validate(world);
        }

        [Fact]
        public void Validate_TamedCreatureWithExistingTamer_DoesNotThrow()
        {
            var world = new World();
            var tamer = new Entity("tamer");
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            taming.IncreaseTrust(tamer.Id, 100f);
            Assert.True(taming.TryTame(tamer.Id));
            creature.AddComponent(taming);
            world.AddEntity(tamer);
            world.AddEntity(creature);

            var validator = new TamingWithExistingTamerValidator();

            validator.Validate(world);
        }

        [Fact]
        public void Validate_TamedCreatureWithMissingTamer_Throws()
        {
            var world = new World();
            var missingTamerId = Guid.NewGuid();
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            taming.IncreaseTrust(missingTamerId, 100f);
            Assert.True(taming.TryTame(missingTamerId));
            creature.AddComponent(taming);
            world.AddEntity(creature);

            var validator = new TamingWithExistingTamerValidator();

            Assert.Throws<Exception>(() => validator.Validate(world));
        }

        [Fact]
        public void Validate_NullWorld_Throws()
        {
            var validator = new TamingWithExistingTamerValidator();

            Assert.Throws<ArgumentNullException>(() => validator.Validate(null!));
        }
    }
}
