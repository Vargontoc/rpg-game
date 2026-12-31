namespace GameCore.Persistence.Snapshots.Components.Generic
{
    public class HungerComponentSnapshot : ComponentSnapshot
    {
        public float MaxSatiety { get; set; }
        public float Satiety { get; set; }
        public float DecayRate { get; set; }
    }
}
