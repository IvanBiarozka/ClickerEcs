using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Leopotam.EcsLite.Unity.Ugui;

namespace ClickToEarn.Systems
{
    public class UnlockBusinessSystem : IEcsInitSystem, IEcsRunSystem, IEcsDestroySystem
    {
        private readonly EcsWorldInject _world = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<UnlockBusinessEvent>> _businessFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<UnlockBusinessEvent> _businessPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                if(revenue.IsAvailable)
                    continue;

                BusinessView businessView = revenue.businessView;
                businessView.unlockButton.onClick.AddListener(() =>
                {
                    // if(businessView.TryUnlock)
                    //     return;
                    //businessView.TryUnlockBusiness();
                    _businessPool.Value.Add(entity);
                });
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int businessEntity in _businessFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(businessEntity);
                    
                    if(revenue.IsAvailable)
                        continue;

                    if(revenue.priceToOpen <= bank.bankBalance)
                    {
                        revenue.IsAvailable = true;
                        bank.bankBalance -= revenue.priceToOpen;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.businessView.UnlockBusiness();
                        revenue.businessView.unlockButton.onClick.RemoveAllListeners();
                    }
                }
            }

            foreach(int businessEntity in _businessFilter.Value)
            {
                _businessPool.Value.Del(businessEntity);
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                revenue.businessView.unlockButton.onClick.RemoveAllListeners();
            }
        }
    }
}