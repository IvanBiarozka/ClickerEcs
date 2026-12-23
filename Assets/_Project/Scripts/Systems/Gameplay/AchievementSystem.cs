using System;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Completes achievements whose condition is met: raises <see cref="AchievementUnlockedEvent"/>
    /// and saves. Runs every frame after gameplay; cheap and allocation-free, and does nothing
    /// once everything is completed.
    /// </summary>
    public class AchievementSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<AchievementComponent>> _achievementFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<AchievementComponent> _achievementPool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<AchievementUnlockedEvent> _unlockedPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        public void Run(IEcsSystems systems)
        {
            bool hasIncomplete = false;
            foreach (int entity in _achievementFilter.Value)
            {
                hasIncomplete |= !_achievementPool.Value.Get(entity).isCompleted;
            }
            if (!hasIncomplete)
                return;

            Metrics metrics = CollectMetrics();
            foreach (int entity in _achievementFilter.Value)
            {
                ref AchievementComponent achievement = ref _achievementPool.Value.Get(entity);
                if (achievement.isCompleted)
                    continue;

                AchievementDefinition definition = _config.Value.Achievements[achievement.definitionIndex];
                if (metrics.ValueOf(definition.type) < definition.target)
                    continue;

                achievement.isCompleted = true;
                _unlockedPool.Value.Raise(entity);
                _saveGamePool.Value.Raise(entity);
            }
        }

        private Metrics CollectMetrics()
        {
            Metrics metrics = default;
            foreach (int bankEntity in _bankFilter.Value)
            {
                metrics.totalEarned += _bankPool.Value.Get(bankEntity).totalEarned;
                if (_prestigePool.Value.Has(bankEntity))
                {
                    metrics.prestigeResets += _prestigePool.Value.Get(bankEntity).resets;
                }
            }

            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                if (revenue.isAvailable)
                {
                    metrics.businessesUnlocked++;
                    metrics.maxBusinessLevel = Math.Max(metrics.maxBusinessLevel, revenue.level);
                }
                if (revenue.hasManager)
                {
                    metrics.managersHired++;
                }
            }
            return metrics;
        }

        private struct Metrics
        {
            public double totalEarned;
            public int businessesUnlocked;
            public int maxBusinessLevel;
            public int managersHired;
            public int prestigeResets;

            public double ValueOf(AchievementType type)
            {
                switch (type)
                {
                    case AchievementType.TotalEarned: return totalEarned;
                    case AchievementType.BusinessesUnlocked: return businessesUnlocked;
                    case AchievementType.BusinessLevel: return maxBusinessLevel;
                    case AchievementType.ManagersHired: return managersHired;
                    case AchievementType.PrestigeResets: return prestigeResets;
                    default: return 0;
                }
            }
        }
    }
}
