namespace GameCore.Persistence.Snapshots.Components.Generic
{
    public class ResourceComponentSnapshot : ComponentSnapshot
    {
        public string ResourceType { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
