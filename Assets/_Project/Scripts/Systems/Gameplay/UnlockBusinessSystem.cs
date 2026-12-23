using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    public class UnlockBusinessSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<UnlockBusinessEvent>> _businessFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<UnlockBusinessEvent> _businessPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int businessEntity in _businessFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(businessEntity);

                    if (revenue.isAvailable)
                        continue;

                    if (revenue.businessDataContainer.PriceToOpen <= bank.bankBalance)
                    {
                        revenue.isAvailable = true;
                        revenue.level = 1;
                        bank.bankBalance -= revenue.businessDataContainer.PriceToOpen;
                        _balanceChangedPool.Value.Raise(bankEntity);
                        _businessChangedPool.Value.Raise(businessEntity);
                        _saveGamePool.Value.Raise(businessEntity);
                    }
                }
            }

            foreach (int businessEntity in _businessFilter.Value)
            {
                _businessPool.Value.Del(businessEntity);
            }
        }
    }
}
