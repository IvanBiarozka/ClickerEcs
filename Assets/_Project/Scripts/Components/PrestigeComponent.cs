namespace ClickToEarn.Components
{
    /// <summary>On the bank entity. Added at startup by <see cref="Systems.Gameplay.InitGameStateSystem"/>.</summary>
    public struct PrestigeComponent
    {
        public long points;
        public int resets;
    }
}
