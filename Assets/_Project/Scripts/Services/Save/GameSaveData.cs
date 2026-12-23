using System;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// Full game state persisted to disk. Each <see cref="businesses"/> entry is
    /// matched back to its business by <see cref="BusinessSaveData.id"/>.
    /// </summary>
    [Serializable]
    public class GameSaveData
    {
        public BusinessSaveData[] businesses;
        public double bankBalance;
        public string lastSaveTimeUtc;
    }
}
