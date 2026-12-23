namespace ClickToEarn.Components
{
    /// <summary>On the bank entity. Added at startup by <see cref="Systems.Gameplay.InitGameStateSystem"/>.</summary>
    public struct DailyRewardComponent
    {
        /// <summary>UTC ticks of the last claim, 0 if never claimed.</summary>
        public long lastClaimTicks;
        public int streak;
    }
}
