using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace WinFormsTestLoading
{
    public class BackgroundService
    {
        private Settings _curSets;
        private System.Threading.Timer? timer;
        public event Action<BackgroundServiceResult>? progressReporter;
        private CancellationTokenSource? cts = new CancellationTokenSource();
        private BackgroundServiceResult currentStatus;
        private readonly object _lock = new();

        public BackgroundService(Settings sets)
        {
            currentStatus = new BackgroundServiceResult
            {
                KbytesLoaded = 0,
                KbytesTotal = 0,
                SpeedKb = 0,
            };
            _curSets = sets;
            ApplySettings(sets);
        }

        public void ApplySettings(Settings newSets)
        {
            lock (_lock)
            {
                if (newSets.Enabled == false)
                {
                    timer?.Change(Timeout.Infinite, Timeout.Infinite);
                    _curSets = newSets;
                    return;
                }

                if (timer == null)
                    timer = new Timer(TimerTick, null, 0, newSets.Interval);
                else
                {
                    if (_curSets.Interval != newSets.Interval)
                        timer?.Change(0, newSets.Interval);
                }
                _curSets = newSets;
            }
        }

        public BackgroundServiceResult GetCurrentStatus()
        {
            lock (_lock)
            {
                currentStatus.RefreshStatus = _curSets.Enabled
                    ? $"Every {_curSets.Interval / 1000} s"
                    : "Disabled";
                return currentStatus;
            }
        }


        //public async Task StopAsync()
        //{
        //    if (!isRunning) return;

        //    cts?.Cancel();
        //    if (timer != null)
        //        await timer.DisposeAsync();

        //    cts?.Dispose();
        //    isRunning = false;
        //    Debug.WriteLine("Timer stopped");
        //}

        private async void TimerTick(object? state)
        {
            Debug.WriteLine("Timer tick...");

            try
            {
                cts?.Token.ThrowIfCancellationRequested();
                //Thread.Sleep(10000);
                //Thread sleep with cancellation:
                cts?.Token.WaitHandle.WaitOne(500);

                if (cts != null)
                    await Task.Delay(500, cts.Token);

                lock (_lock)
                {
                    currentStatus.KbytesLoaded = new Random().Next(10, 10000);
                    currentStatus.KbytesTotal = currentStatus.KbytesLoaded * new Random().Next(1, 5);
                    currentStatus.SpeedKb = new Random().Next(50, 2000);
                    currentStatus.CurrentTime = DateTime.UtcNow;
                }
                progressReporter?.Invoke(currentStatus);
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("Cancelled");
                timer?.Dispose();
            }
        }
    }
}
