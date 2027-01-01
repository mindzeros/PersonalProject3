using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace Server
{
    public sealed class PeriodicPacketSender : IDisposable
    {
        private readonly CancellationTokenSource _cancellation = new();
        private bool _started;
        private bool _disposed;

        public void Start(int intervalMilliseconds, Action send)
        {
            if (_started || _disposed) return;
            if (intervalMilliseconds <= 0) throw new ArgumentOutOfRangeException(nameof(intervalMilliseconds));
            if (send == null) throw new ArgumentNullException(nameof(send));

            _started = true;
            Run(intervalMilliseconds, send, _cancellation.Token).Forget();
        }

        private static async UniTask Run(int interval, Action send, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                bool canceled = await UniTask.Delay(interval, cancellationToken: token).SuppressCancellationThrow();
                if (canceled || token.IsCancellationRequested) return;
                send();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cancellation.Cancel();
            _cancellation.Dispose();
        }
    }
}
