using System;

namespace ClickToEarn.Services.Timing
{
    public sealed class UnityTimeService : ITimeService
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;

        public DateTime UtcNow => DateTime.UtcNow;
    }
}
