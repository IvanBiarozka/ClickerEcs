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

        [Header("Achievements")]
        [SerializeField] private AchievementDefinition[] achievements = new AchievementDefinition[0];

        public IReadOnlyList<AchievementDefinition> Achievements => achievements;
    }
}
