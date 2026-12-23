using System.Globalization;
using GameCore;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Systems;

namespace GameConsole
{
    public class Program
    {
        private const float DetectionRadius = 3f;
        private static float Speed = 5f;

        public static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;


            SimulationHunger();

        }

        private static void SimulationHunger()
        {
            World world = new();
            Simulation simulation = new(world);

            simulation.AddSystem(new HungerSystem());
            Entity criatura = new("criatura");
            HungerComponent h = new(100f, 5f);
            criatura.AddComponent(h);
            world.AddEntity(criatura);

            for(int i = 0; i < 25; i++)
            {
                simulation.Update(1.0);
                Console.WriteLine($"Time {i}s | Satiety: {h.Satiety:F2}");
            }
        }

        private static void SimulatePositions(Entity player)
        {
            Entity rock = new("rock", true, new Vector3(3, 0, 4));
            Entity tree = new("tree", true, new Vector3(-4, 0, 2));
            Entity crystal = new("crystal", true, new Vector3(6, 0, 2));

            Entity[] resources = { rock, tree, crystal };

            Console.WriteLine("=== Posiciones iniciales ===");
            ShowPosition(player);
            foreach (var resource in resources)
            {
                ShowPosition(resource);
            }

            Console.WriteLine();
            Console.WriteLine("=== Distancias iniciales del jugador a cada recurso ===");
            foreach (var resource in resources)
            {
                float distance = Vector3.Distance(player.Transform.Position, resource.Transform.Position);
                Console.WriteLine($"  {player.Name} -> {resource.Name}: {distance:F3} m");
            }

            player.Transform.Translate(Vector3.Forward * 2f);
            player.Transform.Translate(Vector3.Right * 2f);

            Console.WriteLine();
            Console.WriteLine("=== Posición del jugador tras trasladarse 2 m Forward y 2 m Right ===");
            ShowPosition(player);

            Console.WriteLine();
            Console.WriteLine($"=== Recursos dentro del radio de detección ({DetectionRadius} m) ===");
            float sqrRadius = DetectionRadius * DetectionRadius;
            foreach (var resource in resources)
            {
                float sqrDistance = Vector3.SqrDistance(player.Transform.Position, resource.Transform.Position);
                bool detected = sqrDistance <= sqrRadius;
                Console.WriteLine(
                    $"  {resource.Name}: SqrDistance={sqrDistance:F3}, " +
                    $"SqrRadius={sqrRadius:F3} -> {(detected ? "DENTRO" : "fuera")}");
            }
        }

        private static void ShowPosition(Entity gameObject)
        {
            Vector3 position = gameObject.Transform.Position;
            Console.WriteLine($"  {gameObject.Name}: ({position.X}, {position.Y}, {position.Z})");
        }
    }
}
