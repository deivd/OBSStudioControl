using System;
using System.Threading;

namespace OBSStudioControl.OBS.Monitoring
{
    public class StatsMonitor : IDisposable
    {
        private Timer timer;

        public bool Enabled { get; private set; }

        public int IntervalMilliseconds { get; private set; } = 1000;

        public event EventHandler PollRequested;


        public void Enable(int intervalMilliseconds)
        {
            if (intervalMilliseconds < 500)
            {
                intervalMilliseconds = 500;
            }

            IntervalMilliseconds = intervalMilliseconds;

            Disable();

            Enabled = true;

            timer = new Timer(
                _ =>
                {
                    PollRequested?.Invoke(
                        this,
                        EventArgs.Empty
                    );
                },
                null,
                TimeSpan.Zero,
                TimeSpan.FromMilliseconds(
                    IntervalMilliseconds
                )
            );
        }


        public void Disable()
        {
            Enabled = false;

            timer?.Dispose();
            timer = null;
        }


        public void Dispose()
        {
            Disable();
        }
    }
}