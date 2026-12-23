using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Services.Timing;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Credits the bank with the income of all unlocked businesses for this frame
    /// and raises <see cref="BalanceChangedEvent"/> when anything was earned.
    /// </summary>
    public class RevenueSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        public void Run(IEcsSystems systems)
        {
            double revenuePerSecond = 0;
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                if (revenue.isAvailable)
                {
                    revenuePerSecond += revenue.TotalRevenuePerSecond;
                }
            }

            if (revenuePerSecond <= 0)
                return;

            double income = revenuePerSecond * _time.Value.DeltaTime;
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                bank.bankBalance += income;
                _balanceChangedPool.Value.Raise(bankEntity);
            }
        }
    }
}
