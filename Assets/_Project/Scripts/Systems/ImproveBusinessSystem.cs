using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems
{
    public class ImproveBusinessSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<SmallImproveBusinessEvent>> _smallImproveBusinessFilter = default;
        private readonly EcsFilterInject<Inc<HugeImproveBusinessEvent>> _hugeImproveBusinessFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<SmallImproveBusinessEvent> _smallImproveBusinessPool = default;
        private readonly EcsPoolInject<HugeImproveBusinessEvent> _hugeImproveBusinessPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int smallImproveEntity in _smallImproveBusinessFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(smallImproveEntity);
                    
                    if(!revenue.isAvailable)
                        continue;

                    if(revenue.smallImprovementPrice <= bank.bankBalance)
                    {
                        revenue.isSmallImproved = true;
                        bank.bankBalance -= revenue.smallImprovementPrice;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.businessView.SetRevenueText(revenue.GetTotalRevenuePerSecond());
                        revenue.businessView.BuySmallImprovement();
                        revenue.businessView.smallImprovementButton.onClick.RemoveAllListeners();
                    }
                }

                foreach (int hugeImproveEntity in _hugeImproveBusinessFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(hugeImproveEntity);
                    
                    if(!revenue.isAvailable)
                        continue;

                    if(revenue.hugeImprovementPrice <= bank.bankBalance)
                    {
                        revenue.isHugeImproved = true;
                        bank.bankBalance -= revenue.hugeImprovementPrice;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.businessView.SetRevenueText(revenue.GetTotalRevenuePerSecond());
                        revenue.businessView.BuyHugeImprovement();
                        revenue.businessView.hugeImprovementButton.onClick.RemoveAllListeners();
                    }
                }
            }

            foreach(int entity in _smallImproveBusinessFilter.Value)
            {
                _smallImproveBusinessPool.Value.Del(entity);
            }

            foreach(int entity in _hugeImproveBusinessFilter.Value)
            {
                _hugeImproveBusinessPool.Value.Del(entity);
            }
        }
    }
}
