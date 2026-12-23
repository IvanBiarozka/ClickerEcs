using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Services.Timing;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Credits the bank with this frame's income of all unlocked businesses (times the
    /// prestige bonus) and raises <see cref="BalanceChangedEvent"/> when anything was earned.
    /// </summary>
    public class RevenueSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        public void Run(IEcsSystems systems)
        {
            double revenuePerSecond = IncomeQueries.TotalRevenuePerSecond(_revenueFilter.Value, _revenuePool.Value);
            if (revenuePerSecond <= 0)
                return;

            double deltaTime = _time.Value.DeltaTime;
            foreach (int bankEntity in _bankFilter.Value)
            {
                double multiplier = IncomeQueries.PrestigeMultiplier(bankEntity, _prestigePool.Value, _config.Value);
                IncomeQueries.Credit(ref _bankPool.Value.Get(bankEntity), revenuePerSecond * multiplier * deltaTime);
                _balanceChangedPool.Value.Raise(bankEntity);
            }
        }
    }
}
