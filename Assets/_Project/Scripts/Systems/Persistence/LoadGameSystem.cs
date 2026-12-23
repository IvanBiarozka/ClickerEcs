using System;
using System.Collections.Generic;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace ClickToEarn.Systems.Persistence
{
    /// <summary>
    /// Runs once at startup, before <see cref="Systems.View.InitViewsSystem"/>. Reads the
    /// save file and restores the outstanding RevenueComponent fields, the bank
    /// balance, and the last-save timestamp. If no save exists, does nothing
    /// (fresh game).
    ///
    /// Businesses are matched by <see cref="Data.BusinessDataContainer.Id"/>, because
    /// scene conversion order (FindObjectsOfType) is not guaranteed. Saves written
    /// before IDs existed carry no IDs and fall back to filter order.
    /// </summary>
    public class LoadGameSystem : IEcsInitSystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<DailyRewardComponent> _dailyRewardPool = default;
        private readonly EcsPoolInject<LastSaveTimeComponent> _lastSaveTimePool = default;
        private readonly EcsFilterInject<Inc<AchievementComponent>> _achievementFilter = default;
        private readonly EcsPoolInject<AchievementComponent> _achievementPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<SaveService> _saveService = default;

        public void Init(IEcsSystems systems)
        {
            GameSaveData save = _saveService.Value.Load();
            if (save == null)
                return;

            if (HasIds(save))
            {
                RestoreBusinessesById(save);
            }
            else
            {
                RestoreBusinessesByOrder(save);
            }

            RestoreAchievements(save);

            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                bank.bankBalance = save.bankBalance;
                bank.totalEarned = save.totalEarned;
                bank.earnedSinceReset = save.earnedSinceReset;
                if (_prestigePool.Value.Has(bankEntity))
                {
                    ref PrestigeComponent prestige = ref _prestigePool.Value.Get(bankEntity);
                    prestige.points = save.prestigePoints;
                    prestige.resets = save.prestigeResets;
                }
                if (_dailyRewardPool.Value.Has(bankEntity))
                {
                    ref DailyRewardComponent daily = ref _dailyRewardPool.Value.Get(bankEntity);
                    daily.lastClaimTicks = save.dailyRewardLastClaimTicks;
                    daily.streak = save.dailyRewardStreak;
                }

                ref LastSaveTimeComponent last = ref _lastSaveTimePool.Value.Add(bankEntity);
                last.ticks = TryParseTicks(save.lastSaveTimeUtc);
            }
        }

        private void RestoreBusinessesById(GameSaveData save)
        {
            Dictionary<string, BusinessSaveData> byId = new Dictionary<string, BusinessSaveData>();
            foreach (BusinessSaveData data in save.businesses)
            {
                if (string.IsNullOrEmpty(data.id))
                    continue;

                if (!byId.TryAdd(data.id, data))
                {
                    Debug.LogWarning($"[LoadGameSystem] Duplicate business id '{data.id}' in save, keeping the first entry.");
                }
            }

            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                if (byId.TryGetValue(revenue.businessDataContainer.Id ?? string.Empty, out BusinessSaveData data))
                {
                    Apply(ref revenue, data);
                }
            }
        }

        private void RestoreBusinessesByOrder(GameSaveData save)
        {
            int index = 0;
            foreach (int entity in _revenueFilter.Value)
            {
                if (index >= save.businesses.Length)
                    break;

                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                Apply(ref revenue, save.businesses[index++]);
            }
        }

        private void RestoreAchievements(GameSaveData save)
        {
            if (save.completedAchievements == null)
                return;

            HashSet<string> completed = new HashSet<string>(save.completedAchievements);
            foreach (int entity in _achievementFilter.Value)
            {
                ref AchievementComponent achievement = ref _achievementPool.Value.Get(entity);
                achievement.isCompleted = completed.Contains(_config.Value.Achievements[achievement.definitionIndex].id);
            }
        }

        private static void Apply(ref RevenueComponent revenue, BusinessSaveData data)
        {
            revenue.level = Math.Max(1, data.level);
            revenue.level = Math.Min(revenue.level, revenue.businessDataContainer.MaxLevel);
            revenue.isAvailable = data.isAvailable;
            revenue.isSmallImproved = data.isSmallImproved;
            revenue.isHugeImproved = data.isHugeImproved;
            revenue.hasManager = data.hasManager;
        }

        private static bool HasIds(GameSaveData save)
        {
            foreach (BusinessSaveData data in save.businesses)
            {
                if (!string.IsNullOrEmpty(data.id))
                    return true;
            }

            return false;
        }

        private static long TryParseTicks(string isoUtc)
        {
            if (string.IsNullOrEmpty(isoUtc))
            {
                return 0;
            }

            return DateTime.TryParse(isoUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime dt)
                ? dt.ToUniversalTime().Ticks
                : 0;
        }
    }
}
