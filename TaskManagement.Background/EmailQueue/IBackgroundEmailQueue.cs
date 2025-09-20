using System;

namespace TaskManagement.Background.EmailQueue
{
    public interface IBackgroundEmailQueue
    {
        void EnqueueEmail(BackgroundEmail email);
        bool TryDequeue(out BackgroundEmail? email);
    }

    public record BackgroundEmail(string To, string Subject, string Body)
    {
        public BackgroundEmail() : this(string.Empty, string.Empty, string.Empty) { }
    }
}
