using System;
using ClickToEarn.Services.Timing;

namespace ClickToEarn.Tests.EditMode
{
    public sealed class FakeTimeService : ITimeService
    {
        public float DeltaTime { get; set; } = 1f / 60f;

        public DateTime UtcNow { get; set; } = new DateTime(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);
    }
}
