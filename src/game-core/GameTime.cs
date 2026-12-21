using System.Diagnostics;

namespace GameCore
{
    public sealed class GameTime
    {
        private  readonly Stopwatch stopwatch = new Stopwatch();

        public float DeltaTime { get; private set; }
        public double ElapsedTime { get; private set; }
        public long FrameCount { get; private set; }

        public void Start()
        {
            stopwatch.Restart();
            DeltaTime = 0;
            FrameCount = 0;
            ElapsedTime = 0;
        }

        public void Tick()
        {
            double  currentTime = stopwatch.Elapsed.TotalSeconds;
            DeltaTime = (float)(currentTime - ElapsedTime);
            ElapsedTime = currentTime;
            FrameCount++;
        }
    }
}