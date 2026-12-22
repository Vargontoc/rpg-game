using System;
using System.Diagnostics;
using System.Threading;

namespace GameCore
{
    public sealed class GameLoop
    {
        private readonly GameTime _gameTime = new();
        public bool IsRunning { get; private set; }
        private readonly Stopwatch _frameTimer = new();
        public int TargetFrameRate { get; private set; } = 60;
        public double FixedDeltaTime { get; private set; } = 0.02;
        private double _accumulator;

        private double WaitTime => 1.0 / TargetFrameRate;

        public void Run(Action<GameTime> update, Action<double> fixedUpdate)
        {
            _gameTime.Start();
            _accumulator = 0;
            IsRunning = true;

            try
            {
                while (IsRunning)
                {
                    _frameTimer.Restart();
                    _gameTime.Tick();
                    update(_gameTime);
                    _accumulator += _gameTime.DeltaTime;
                    while (_accumulator >= FixedDeltaTime)
                    {
                        fixedUpdate(FixedDeltaTime);
                        _accumulator -= FixedDeltaTime;
                    }

                    if (!IsRunning)
                    {
                        break;
                    }

                    WaitForNextFrame();
                }
                
            }finally
            {
                IsRunning = false;
            }
        }

        private void WaitForNextFrame()
        {
            const double spinReserveSeconds = 0.002;
            double remaining = WaitTime - _frameTimer.Elapsed.TotalSeconds;
            if (remaining <= 0)
            {
                return;
            }

            int sleepMilliseconds = (int)((remaining - spinReserveSeconds) * 1000);
            if (sleepMilliseconds > 0)
            {
                Thread.Sleep(sleepMilliseconds);
            }

            while (_frameTimer.Elapsed.TotalSeconds < WaitTime)
            {
                Thread.SpinWait(100);
            }
        }

        public void Stop() => IsRunning = false;

    }
}