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
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;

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

                    if(revenue.businessDataContainer.SmallImprovementPrice <= bank.bankBalance)
                    {
                        revenue.isSmallImproved = true;
                        bank.bankBalance -= revenue.businessDataContainer.SmallImprovementPrice;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.businessView.SetRevenueText(revenue.TotalRevenuePerSecond);
                        revenue.businessView.BuySmallImprovement();
                        revenue.businessView.smallImprovementButton.onClick.RemoveAllListeners();
                        if (!_saveGamePool.Value.Has(smallImproveEntity))
                            _saveGamePool.Value.Add(smallImproveEntity);
                    }
                }

                foreach (int hugeImproveEntity in _hugeImproveBusinessFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(hugeImproveEntity);
                    
                    if(!revenue.isAvailable)
                        continue;

                    if(revenue.businessDataContainer.HugeImprovementPrice <= bank.bankBalance)
                    {
                        revenue.isHugeImproved = true;
                        bank.bankBalance -= revenue.businessDataContainer.HugeImprovementPrice;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.businessView.SetRevenueText(revenue.TotalRevenuePerSecond);
                        revenue.businessView.BuyHugeImprovement();
                        revenue.businessView.hugeImprovementButton.onClick.RemoveAllListeners();
                        if (!_saveGamePool.Value.Has(hugeImproveEntity))
                            _saveGamePool.Value.Add(hugeImproveEntity);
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
