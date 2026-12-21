using System.Diagnostics;
using System.Globalization;
using GameCore;
using GameCore.Mathematics;
using Microsoft.Win32.SafeHandles;

namespace GameConsole
{
    public class Program
    {
        private const float DetectionRadius = 3f;
        private static float Speed = 5f;

        public static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;


            GameLoop loop = new();
            GameObject player = new("player");
            loop.Run(gameTime => {
                if(gameTime.ElapsedTime >= 3.0)
                {
                    loop.Stop();
                }
            }, fixedDeltaTime => {
                player.Transform.Translate(Vector3.Forward * Speed * (float)fixedDeltaTime);
            });



            ShowPosition(player);

        }

        private static void SimulatePositions(GameObject player)
        {
            GameObject rock = new("rock", true, new Vector3(3, 0, 4));
            GameObject tree = new("tree", true, new Vector3(-4, 0, 2));
            GameObject crystal = new("crystal", true, new Vector3(6, 0, 2));

            GameObject[] resources = { rock, tree, crystal };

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

        private static void ShowPosition(GameObject gameObject)
        {
            Vector3 position = gameObject.Transform.Position;
            Console.WriteLine($"  {gameObject.Name}: ({position.X}, {position.Y}, {position.Z})");
        }
    }
}
