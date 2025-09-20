using System.Collections.Concurrent;

namespace TaskManagement.Background.EmailQueue
{
    public class BackgroundEmailQueue : IBackgroundEmailQueue
    {
        private readonly ConcurrentQueue<BackgroundEmail> _q = new();
        public void EnqueueEmail(BackgroundEmail email) => _q.Enqueue(email);
        public bool TryDequeue(out BackgroundEmail? email) => _q.TryDequeue(out email);
    }
}
