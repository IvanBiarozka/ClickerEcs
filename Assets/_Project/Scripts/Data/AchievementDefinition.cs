using System;
using UnityEngine;

namespace ClickToEarn.Data
{
    public enum AchievementType
    {
        /// <summary>Lifetime earnings (BankComponent.totalEarned) reach the target.</summary>
        TotalEarned,
        /// <summary>Number of unlocked businesses reaches the target.</summary>
        BusinessesUnlocked,
        /// <summary>Any business reaches the target level.</summary>
        BusinessLevel,
        /// <summary>Number of hired managers reaches the target.</summary>
        ManagersHired,
        /// <summary>Number of prestige resets reaches the target.</summary>
        PrestigeResets
    }

    /// <summary>One achievement in <see cref="GameConfig.Achievements"/>.</summary>
    [Serializable]
    public class AchievementDefinition
    {
        [Tooltip("Save key. Unique, never change after release.")]
        public string id;
        public string title;
        public AchievementType type;
        [Min(0f)] public double target;
    }
}
