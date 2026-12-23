namespace ClickToEarn.Events
{
    /// <summary>
    /// One-frame tag on the bank entity whose balance changed. Read by
    /// <see cref="Systems.View.MoneyViewSystem"/>, removed at frame end.
    /// </summary>
    public struct BalanceChangedEvent
    { }
}
