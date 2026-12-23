using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    public class HireManagerSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<HireManagerEvent>> _hireFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<HireManagerEvent> _hirePool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int businessEntity in _hireFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(businessEntity);

                    if (!revenue.isAvailable || revenue.hasManager)
                        continue;

                    double price = revenue.businessDataContainer.ManagerPrice;
                    if (price <= bank.bankBalance)
                    {
                        revenue.hasManager = true;
                        bank.bankBalance -= price;
                        _balanceChangedPool.Value.Raise(bankEntity);
                        _businessChangedPool.Value.Raise(businessEntity);
                        _saveGamePool.Value.Raise(businessEntity);
                    }
                }
            }

            foreach (int businessEntity in _hireFilter.Value)
            {
                _hirePool.Value.Del(businessEntity);
            }
        }
    }
}
