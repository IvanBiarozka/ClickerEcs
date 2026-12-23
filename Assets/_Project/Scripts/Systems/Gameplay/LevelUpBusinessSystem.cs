using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    public class LevelUpBusinessSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<LevelUpBusinessEvent>> _levelUpFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<LevelUpBusinessEvent> _levelUpPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int levelUpEntity in _levelUpFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(levelUpEntity);

                    if (!revenue.isAvailable || revenue.IsMaxLevel)
                        continue;

                    if (revenue.LevelUpPrice <= bank.bankBalance)
                    {
                        bank.bankBalance -= revenue.LevelUpPrice;
                        revenue.level++;
                        _balanceChangedPool.Value.Raise(bankEntity);
                        _businessChangedPool.Value.Raise(levelUpEntity);
                        _saveGamePool.Value.Raise(levelUpEntity);
                    }
                }
            }

            foreach (int levelUpEntity in _levelUpFilter.Value)
            {
                _levelUpPool.Value.Del(levelUpEntity);
            }
        }
    }
}
