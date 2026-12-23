namespace ClickToEarn.Events
{
    /// <summary>
    /// One-frame tag raised on any business that just changed
    /// (unlock / level up / improvement). Drives <see cref="Systems.Persistence.SaveGameSystem"/>.
    /// </summary>
    public struct SaveGameEvent
    { }
}
