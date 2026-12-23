using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Services.Timing;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Handles <see cref="ClaimDailyRewardEvent"/>: if today's reward is available, credits
    /// it (not counted as business earnings), advances the streak and saves.
    /// </summary>
    public class DailyRewardSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<ClaimDailyRewardEvent, BankComponent, DailyRewardComponent>> _claimFilter = default;
        private readonly EcsFilterInject<Inc<ClaimDailyRewardEvent>> _anyClaimFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<ClaimDailyRewardEvent> _claimPool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<DailyRewardComponent> _dailyRewardPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _claimFilter.Value)
            {
                ref DailyRewardComponent daily = ref _dailyRewardPool.Value.Get(bankEntity);
                if (!DailyRewardRules.IsAvailable(daily.lastClaimTicks, _time.Value.UtcNow))
                    continue;

                int streak = DailyRewardRules.NextStreak(daily.lastClaimTicks, daily.streak, _time.Value.UtcNow,
                    _config.Value.DailyRewardMaxStreak);
                _bankPool.Value.Get(bankEntity).bankBalance += CurrentReward(bankEntity, streak);
                daily.streak = streak;
                daily.lastClaimTicks = _time.Value.UtcNow.Ticks;

                _balanceChangedPool.Value.Raise(bankEntity);
                _saveGamePool.Value.Raise(bankEntity);
            }

            foreach (int entity in _anyClaimFilter.Value)
            {
                _claimPool.Value.Del(entity);
            }
        }

        private double CurrentReward(int bankEntity, int streak)
        {
            double revenuePerSecond = IncomeQueries.TotalRevenuePerSecond(_revenueFilter.Value, _revenuePool.Value)
                * IncomeQueries.PrestigeMultiplier(bankEntity, _prestigePool.Value, _config.Value);
            return DailyRewardRules.Reward(revenuePerSecond, _config.Value.DailyRewardRevenueMinutes,
                _config.Value.DailyRewardMinimum, streak);
        }
    }
}
