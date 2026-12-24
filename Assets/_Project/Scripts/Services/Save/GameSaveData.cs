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
        /// <summary>Format version, see <see cref="SaveMigrations"/>. 0 in files written before versioning.</summary>
        public int version;
        public BusinessSaveData[] businesses;
        public double bankBalance;
        public double totalEarned;
        public double earnedSinceReset;
        public long prestigePoints;
        public int prestigeResets;
        public string[] completedAchievements;
        public long dailyRewardLastClaimTicks;
        public int dailyRewardStreak;
        public string lastSaveTimeUtc;
    }
}
