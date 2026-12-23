using System.Collections.Generic;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using ClickToEarn.Events;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Persistence
{
    /// <summary>
    /// Persists the game whenever at least one <see cref="SaveGameEvent"/> is raised
    /// during a frame (unlock / level up / improvement). Snapshots every business's
    /// outstanding RevenueComponent fields plus the bank balance and writes once.
    /// </summary>
    public class SaveGameSystem : IEcsRunSystem, IEcsDestroySystem
    {
        private readonly EcsFilterInject<Inc<SaveGameEvent>> _saveFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<DailyRewardComponent> _dailyRewardPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _savePool = default;
        private readonly EcsFilterInject<Inc<AchievementComponent>> _achievementFilter = default;
        private readonly EcsPoolInject<AchievementComponent> _achievementPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<SaveService> _saveService = default;

        public void Run(IEcsSystems systems)
        {
            if (_saveFilter.Value.GetEntitiesCount() == 0)
                return;
            
            SaveProgress();

            foreach (int entity in _saveFilter.Value)
            {
                _savePool.Value.Del(entity);
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            SaveProgress();
            
            foreach (int entity in _saveFilter.Value)
            {
                _savePool.Value.Del(entity);
            }
        }

        /// <summary>
        /// Writes the current state immediately. Called by the entry point when the
        /// app is paused, because mobile OSes may kill it without <c>OnDestroy</c>.
        /// </summary>
        public void SaveProgress()
        {
            GameSaveData data = GetGameSaveData();
            _saveService.Value.Save(data);
        }

        private GameSaveData GetGameSaveData()
        {
            GameSaveData data = new GameSaveData
            {
                businesses = new BusinessSaveData[_revenueFilter.Value.GetEntitiesCount()]
            };

            int index = 0;
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                data.businesses[index++] = new BusinessSaveData
                {
                    id = revenue.businessDataContainer.Id,
                    level = revenue.level,
                    isAvailable = revenue.isAvailable,
                    isSmallImproved = revenue.isSmallImproved,
                    isHugeImproved = revenue.isHugeImproved,
                    hasManager = revenue.hasManager
                };
            }

            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                data.bankBalance = bank.bankBalance;
                data.totalEarned = bank.totalEarned;
                data.earnedSinceReset = bank.earnedSinceReset;
                if (_prestigePool.Value.Has(bankEntity))
                {
                    ref PrestigeComponent prestige = ref _prestigePool.Value.Get(bankEntity);
                    data.prestigePoints = prestige.points;
                    data.prestigeResets = prestige.resets;
                }
                if (_dailyRewardPool.Value.Has(bankEntity))
                {
                    ref DailyRewardComponent daily = ref _dailyRewardPool.Value.Get(bankEntity);
                    data.dailyRewardLastClaimTicks = daily.lastClaimTicks;
                    data.dailyRewardStreak = daily.streak;
                }
            }

            data.completedAchievements = CompletedAchievementIds();
            return data;
        }

        private string[] CompletedAchievementIds()
        {
            List<string> ids = new List<string>();
            foreach (int entity in _achievementFilter.Value)
            {
                ref AchievementComponent achievement = ref _achievementPool.Value.Get(entity);
                if (achievement.isCompleted)
                {
                    ids.Add(_config.Value.Achievements[achievement.definitionIndex].id);
                }
            }
            return ids.ToArray();
        }
    }
}
