using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using ClickToEarn.Services.Timing;
using ClickToEarn.Systems.Gameplay;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>Feeds daily reward state to the button every frame; the view skips unchanged values.</summary>
    public class DailyRewardViewSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent, DailyRewardComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<DailyRewardViewComponent>> _viewFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<DailyRewardComponent> _dailyRewardPool = default;
        private readonly EcsPoolInject<DailyRewardViewComponent> _viewPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        public void Run(IEcsSystems systems)
        {
            if (_viewFilter.Value.GetEntitiesCount() == 0)
                return;

            GameConfig config = _config.Value;
            System.DateTime now = _time.Value.UtcNow;
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref DailyRewardComponent daily = ref _dailyRewardPool.Value.Get(bankEntity);
                bool isAvailable = DailyRewardRules.IsAvailable(daily.lastClaimTicks, now);
                int streak = DailyRewardRules.NextStreak(daily.lastClaimTicks, daily.streak, now, config.DailyRewardMaxStreak);
                double revenuePerSecond = IncomeQueries.TotalRevenuePerSecond(_revenueFilter.Value, _revenuePool.Value)
                    * IncomeQueries.PrestigeMultiplier(bankEntity, _prestigePool.Value, config);
                double reward = DailyRewardRules.Reward(revenuePerSecond, config.DailyRewardRevenueMinutes,
                    config.DailyRewardMinimum, streak);

                foreach (int viewEntity in _viewFilter.Value)
                {
                    _viewPool.Value.Get(viewEntity).view.Render(isAvailable, streak, reward, DailyRewardRules.TimeUntilNext(now));
                }
            }
        }
    }
}
