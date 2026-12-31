namespace GameCore.Persistence.Snapshots.Components.Generic
{
    public class HealthComponentSnapshot : ComponentSnapshot
    {
        public int MaxHealth { get; set; }
        public int Health { get; set; }
    }
}
