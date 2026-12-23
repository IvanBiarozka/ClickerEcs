namespace ClickToEarn.Events
{
    /// <summary>
    /// One-frame tag on a business whose state changed (load, unlock, level up,
    /// improvement). Read by <see cref="Systems.View.BusinessViewSystem"/>, removed at frame end.
    /// </summary>
    public struct BusinessChangedEvent
    { }
}
