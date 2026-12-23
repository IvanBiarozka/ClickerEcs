namespace ClickToEarn.Events
{
    /// <summary>
    /// One-frame event on the bank after offline income was credited at startup.
    /// Shown by <see cref="Systems.View.OfflineIncomeViewSystem"/>, removed at frame end.
    /// </summary>
    public struct OfflineIncomeEarnedEvent
    {
        public double amount;
        public double seconds;
    }
}
