using System;

namespace ClickToEarn.Components
{
    /// <summary>
    /// Attached to the bank entity on load. Holds the UTC time the previous
    /// save was written, so a future system can compute offline earnings, etc.
    /// Stored as ticks to survive serialization trivially.
    /// </summary>
    [Serializable]
    public struct LastSaveTimeComponent
    {
        public long ticks;
    }
}
