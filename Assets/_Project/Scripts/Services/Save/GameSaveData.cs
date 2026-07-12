using System;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// Full game state persisted to disk. The <see cref="businesses"/> array
    /// follows scene index order (the iteration order of the RevenueComponent filter),
    /// so each entry maps back to the same business on the next session.
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        public BusinessSaveData[] businesses;
        public float bankBalance;
        public string lastSaveTimeUtc;
    }
}
