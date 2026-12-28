using System;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Map;
using GameCore.Mathematics;
using Xunit;

namespace GameCore.Tests.Map
{
    public class WorldTests
    {
        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void GetEntitiesInRadius_InvalidRadius_Throws(float radius)
        {
            var world = new World();

            Assert.Throws<ArgumentException>(
                () => world.GetEntitiesInRadius(Vector3.Zero, radius));
        }

        [Fact]
        public void GetEntitiesInRadius_IncludesEntitiesOnBoundaryAndExcludesOutside()
        {
            var world = new World();
            var origin = new Entity("origin", true, Vector3.Zero);
            var onBoundary = new Entity("boundary", true, new Vector3(3f, 4f, 0f));
            var outside = new Entity("outside", true, new Vector3(5.001f, 0f, 0f));
            world.AddEntity(origin);
            world.AddEntity(onBoundary);
            world.AddEntity(outside);

            var result = world.GetEntitiesInRadius(Vector3.Zero, 5f).ToList();

            Assert.Contains(result, e => e.Id == onBoundary.Id);
            Assert.DoesNotContain(result, e => e.Id == outside.Id);
        }

        [Fact]
        public void GetEntitiesInRadius_ExcludesInactiveEntities()
        {
            var world = new World();
            var active = new Entity("active", true, new Vector3(1f, 0f, 0f));
            var inactive = new Entity("inactive", false, new Vector3(1f, 0f, 0f));
            world.AddEntity(active);
            world.AddEntity(inactive);

            var result = world.GetEntitiesInRadius(Vector3.Zero, 2f).ToList();

            Assert.Contains(result, e => e.Id == active.Id);
            Assert.DoesNotContain(result, e => e.Id == inactive.Id);
        }

        [Fact]
        public void GetEntitiesInRadius_ExcludesEntitiesByIds()
        {
            var world = new World();
            var excluded1 = new Entity("excluded-1", true, new Vector3(1f, 0f, 0f));
            var excluded2 = new Entity("excluded-2", true, new Vector3(0f, 0f, 1f));
            var included = new Entity("included", true, new Vector3(1f, 0f, 0f));
            world.AddEntity(excluded1);
            world.AddEntity(excluded2);
            world.AddEntity(included);

            var excludeIds = new[] { excluded1.Id, excluded2.Id };
            var result = world.GetEntitiesInRadius(Vector3.Zero, 2f, excludeIds).ToList();

            Assert.DoesNotContain(result, e => e.Id == excluded1.Id);
            Assert.DoesNotContain(result, e => e.Id == excluded2.Id);
            Assert.Contains(result, e => e.Id == included.Id);
        }

        [Fact]
        public void GetEntitiesInRadius_RadiusZero_IncludesOnlyEntitiesAtOrigin()
        {
            var world = new World();
            var atOrigin = new Entity("at-origin", true, Vector3.Zero);
            var other = new Entity("other", true, new Vector3(1f, 0f, 0f));
            world.AddEntity(atOrigin);
            world.AddEntity(other);

            var result = world.GetEntitiesInRadius(Vector3.Zero, 0f).ToList();

            Assert.Contains(result, e => e.Id == atOrigin.Id);
            Assert.DoesNotContain(result, e => e.Id == other.Id);
        }

        [Fact]
        public void GetEntitiesInRadiusGeneric_FiltersByComponentAndOtherCriteria()
        {
            var world = new World();
            var included = new Entity("included", true, new Vector3(1f, 0f, 0f));
            included.AddComponent(new HealthComponent(100));

            var withoutComponent = new Entity("without-component", true, new Vector3(1f, 0f, 0f));

            var inactive = new Entity("inactive", false, new Vector3(1f, 0f, 0f));
            inactive.AddComponent(new HealthComponent(100));

            var excluded = new Entity("excluded", true, new Vector3(1f, 0f, 0f));
            excluded.AddComponent(new HealthComponent(100));

            var outsideRadius = new Entity("outside", true, new Vector3(10f, 0f, 0f));
            outsideRadius.AddComponent(new HealthComponent(100));

            world.AddEntity(included);
            world.AddEntity(withoutComponent);
            world.AddEntity(inactive);
            world.AddEntity(excluded);
            world.AddEntity(outsideRadius);

            var result = world
                .GetEntitiesInRadius<HealthComponent>(Vector3.Zero, 2f, new[] { excluded.Id })
                .ToList();

            Assert.Single(result);
            Assert.Contains(result, e => e.Id == included.Id);
        }

        [Fact]
        public void GetEntitiesInRadiusGeneric_RadiusZero_IncludesOnlyEntitiesAtOriginWithComponent()
        {
            var world = new World();
            var included = new Entity("included", true, Vector3.Zero);
            included.AddComponent(new HealthComponent(100));

            var withoutComponent = new Entity("without-component", true, Vector3.Zero);

            var otherPosition = new Entity("other-position", true, new Vector3(1f, 0f, 0f));
            otherPosition.AddComponent(new HealthComponent(100));

            world.AddEntity(included);
            world.AddEntity(withoutComponent);
            world.AddEntity(otherPosition);

            var result = world.GetEntitiesInRadius<HealthComponent>(Vector3.Zero, 0f).ToList();

            Assert.Single(result);
            Assert.Contains(result, e => e.Id == included.Id);
        }

       

        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        [InlineData(float.NegativeInfinity)]
        public void GetEntitiesInRadiusGeneric_InvalidRadius_Throws(float radius)
        {
            var world = new World();

            Assert.Throws<ArgumentException>(
                () => world.GetEntitiesInRadius<HealthComponent>(Vector3.Zero, radius));
        }
    }
}
