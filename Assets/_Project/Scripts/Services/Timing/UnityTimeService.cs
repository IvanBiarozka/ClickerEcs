namespace ClickToEarn.Services.Timing
{
    public sealed class UnityTimeService : ITimeService
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;
    }
}
