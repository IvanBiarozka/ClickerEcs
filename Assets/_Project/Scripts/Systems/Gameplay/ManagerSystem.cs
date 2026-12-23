using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Automation: every business with a hired manager buys its next level as soon as the
    /// bank can afford it (at most one level per business per frame). Runs after the player's
    /// own purchases. Does not raise <see cref="SaveGameEvent"/> — late game this would save
    /// every frame; <see cref="Persistence.AutosaveSystem"/> persists the progress instead.
    /// </summary>
    public class ManagerSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int businessEntity in _revenueFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(businessEntity);
                    if (!revenue.hasManager || !revenue.isAvailable || revenue.IsMaxLevel)
                        continue;

                    double price = revenue.LevelUpPrice;
                    if (price > bank.bankBalance)
                        continue;

                    bank.bankBalance -= price;
                    revenue.level++;
                    _balanceChangedPool.Value.Raise(bankEntity);
                    _businessChangedPool.Value.Raise(businessEntity);
                }
            }
        }
    }
}
