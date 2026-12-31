using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Mathematics;
using GameCore.Spatial;

namespace GameCore.Entities
{
    public class Entity
    {
        public SpatialTransform Transform { get; } = new SpatialTransform();
        public string Name { get; private set; }
        public Guid Id { get; }
        public bool Active { get; set; }
        
        protected Dictionary<Type, List<Component>> ComponentMap { get; } = new();

        public Entity(Guid id, string name, bool active = true, Vector3 position = default)
        {
            if(id == Guid.Empty) throw new ArgumentException("Invalid ID", nameof(id));
            if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Invalid name", nameof(name));
            
            Id = id;
            Name = name;
            Active = active;
            Transform.Position = position;
        }

        public Entity(string name, bool active = true, Vector3 position = default) : this(Guid.NewGuid(), name, active, position) {}

        public void AddComponent<T>(T component) where T : Component
        {
            if(component == null || (component.Owner != null && component.Owner != this)) return;

            component.Owner = this;
            if(!ComponentMap.ContainsKey(component.GetType()))
                ComponentMap[component.GetType()] = new List<Component>();

            if(!IsAlreadyRegistered(component))
                ComponentMap[component.GetType()].Add(component);
        }


        public IReadOnlyList<T> GetComponents<T>() where T : Component
        {
            return ComponentMap.TryGetValue(typeof(T), out var components) ? components.Cast<T>().ToList() 
                : Array.Empty<T>();
        }

        public IReadOnlyList<Component> GetComponents(Type componentType)
        {
            if (componentType == null)
            {
                throw new ArgumentNullException(nameof(componentType));
            }

            return ComponentMap.TryGetValue(componentType, out var components)
                ? components
                : Array.Empty<Component>();
        }

        public bool IsAlreadyRegistered<T>(T component) where T : Component
        {
            
            if(ComponentMap.ContainsKey(component.GetType()))
            {
                var list = ComponentMap[component.GetType()];
                return list.Find(c => c == component) != null;
            }
            return false;
        }

        public bool HasAnyComponent<T>() where T : Component =>
            ComponentMap.TryGetValue(typeof(T), out var components) && components.Count > 0;

        public int ComponentCount<T>() where T : Component =>
            ComponentMap.TryGetValue(typeof(T), out var components) ? components.Count : 0;
            
        public void RemoveComponent<T>(T component) where T : Component
        {
            if(component == null || (component.Owner != null && component.Owner != this)) return;
            
            if(ComponentMap.ContainsKey(component.GetType()))
                ComponentMap[component.GetType()] .Remove(component);
            component.Owner = null;
        }

        public IEnumerable<Component> GetAllComponents() => ComponentMap.Values.SelectMany(x => x);

        public override bool Equals(object obj) => obj is Entity go && go.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();
    
    }
}