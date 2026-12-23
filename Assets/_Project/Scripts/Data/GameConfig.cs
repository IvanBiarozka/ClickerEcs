using System.Collections.Generic;
using UnityEngine;

namespace ClickToEarn.Data
{
    /// <summary>
    /// Game-wide tuning (one asset: Data/GameConfig.asset). Registered in VContainer by
    /// <see cref="Infrastructure.GameLifetimeScope"/> and passed to systems via ecslite-di.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Businesses")]
        [Tooltip("Businesses in display order. Cards are spawned from this list at startup.")]
        [SerializeField] private BusinessDataContainer[] businesses = new BusinessDataContainer[0];

        public IReadOnlyList<BusinessDataContainer> Businesses => businesses;

        [Header("Saving")]
        [Tooltip("Progress is saved at least this often, in addition to saves after purchases and on pause.")]
        [field:SerializeField] [Min(1f)] public float AutosaveIntervalSeconds {get; private set;} = 30f;

        [Header("Offline income")]
        [Tooltip("Time away beyond this is not paid.")]
        [field:SerializeField] [Min(0f)] public float OfflineIncomeMaxHours {get; private set;} = 8f;
        [Tooltip("Shorter absences pay nothing and show no popup.")]
        [field:SerializeField] [Min(0f)] public float OfflineIncomeMinSeconds {get; private set;} = 60f;

        [Header("Prestige")]
        [Tooltip("Points for a reset = floor(sqrt(earned since last reset / this)).")]
        [field:SerializeField] [Min(1f)] public double PrestigeEarningsPerPoint {get; private set;} = 1000;
        [Tooltip("Revenue bonus per prestige point, percent.")]
        [field:SerializeField] [Min(0f)] public float PrestigeBonusPercentPerPoint {get; private set;} = 10f;

        [Header("Daily reward")]
        [Tooltip("Reward = max(minimum, revenue for these minutes) × streak day.")]
        [field:SerializeField] [Min(0f)] public float DailyRewardRevenueMinutes {get; private set;} = 30f;
        [field:SerializeField] [Min(0f)] public double DailyRewardMinimum {get; private set;} = 100;
        [Tooltip("Claiming on consecutive UTC days grows the streak up to this day.")]
        [field:SerializeField] [Min(1)] public int DailyRewardMaxStreak {get; private set;} = 7;

        [Header("Achievements")]
        [SerializeField] private AchievementDefinition[] achievements = new AchievementDefinition[0];

        public IReadOnlyList<AchievementDefinition> Achievements => achievements;
    }
}
