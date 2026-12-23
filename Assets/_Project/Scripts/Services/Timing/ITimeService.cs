namespace ClickToEarn.Services.Timing
{
    /// <summary>Frame time source; injected so systems can be tested with a fixed step.</summary>
    public interface ITimeService
    {
        float DeltaTime { get; }
    }
}
