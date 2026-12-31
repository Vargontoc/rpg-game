namespace GameCore.Components
{
    using System;
    using GameCore.Entities;

    public abstract class Component
    {
        public Guid Id { get; }
        public Entity? Owner { get; internal set; }
        public bool Enabled { get; set;} = true;
        
        protected Component() :this(Guid.NewGuid()) {}
        protected Component(Guid id) { 
            if(id == Guid.Empty) throw new ArgumentException("Invalid ID", nameof(id));
            Id = id;
        }

        public override bool Equals(object obj) => obj is Component c && c.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();

    }
}