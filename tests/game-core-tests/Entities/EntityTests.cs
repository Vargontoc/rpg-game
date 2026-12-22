using GameCore.Components;
using GameCore.Entities;
using Xunit;

namespace GameCore.Tests.Entities
{
    class TestComponent : Component {}


    public class EntityTests
    {
        [Fact]
        public void Add_And_Get_Component()
        {
            var entity = new Entity("Test");
            var comp = new TestComponent();

            entity.AddComponent(comp);
            Assert.Single(entity.GetComponents<TestComponent>());
            Assert.True(entity.HasAnyComponent<TestComponent>());
            Assert.Equal(1, entity.ComponentCount<TestComponent>());
        }

        [Fact]
        public void Add_Twice_Component()
        {
            var entity = new Entity("Test");
            var comp = new TestComponent();
            entity.AddComponent(comp);
            entity.AddComponent(comp);
            Assert.Equal(1, entity.ComponentCount<TestComponent>());

            var comp1 = new TestComponent();
            entity.AddComponent(comp1);
            Assert.Equal(2, entity.ComponentCount<TestComponent>());
        }

        [Fact]
        public void Other_Entity_Component()
        {
            var entity = new Entity("Test");
            var comp = new TestComponent();
            var other = new Entity("Other");
            entity.AddComponent(comp);
            other.AddComponent(comp);
            Assert.Equal(1, entity.ComponentCount<TestComponent>());
            Assert.Equal(0, other.ComponentCount<TestComponent>());
        }

        [Fact]
        public void Remove_Component()
        {
            var entity = new Entity("Test");
            var comp = new TestComponent();
            entity.AddComponent(comp);
            entity.RemoveComponent(comp);
            Assert.Equal(0, entity.ComponentCount<TestComponent>());
            Assert.Null(comp.Owner);
        }

        [Fact]
        public void Remove_Component_Using_Base_Class_Reference()
        {
            var entity = new Entity("Test");
            var health = new HealthComponent(100);
            entity.AddComponent(health);

            Component baseReference = health;
            entity.RemoveComponent(baseReference);

            Assert.Equal(0, entity.ComponentCount<HealthComponent>());
            Assert.Empty(entity.GetComponents<HealthComponent>());
            Assert.False(entity.HasAnyComponent<HealthComponent>());
            Assert.Null(health.Owner);
        }
    }
}