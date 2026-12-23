using ClickToEarn.Services.Timing;

namespace ClickToEarn.Tests.EditMode
{
    public sealed class FakeTimeService : ITimeService
    {
        public float DeltaTime { get; set; } = 1f / 60f;
    }
}
