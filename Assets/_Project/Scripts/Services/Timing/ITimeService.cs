using System;

namespace ClickToEarn.Services.Timing
{
    /// <summary>Time source; injected so systems can be tested with a fixed step and a fake clock.</summary>
    public interface ITimeService
    {
        float DeltaTime { get; }

        DateTime UtcNow { get; }
    }
}
