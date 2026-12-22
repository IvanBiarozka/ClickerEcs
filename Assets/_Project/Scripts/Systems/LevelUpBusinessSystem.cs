using ClickToEarn.Components;
using ClickToEarn.Events;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace ClickToEarn.Systems
{
    public class LevelUpBusinessSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<LevelUpBusinessEvent>> _levelUpFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<LevelUpBusinessEvent> _levelUpPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                foreach (int levelUpEntity in _levelUpFilter.Value)
                {
                    ref RevenueComponent revenue = ref _revenuePool.Value.Get(levelUpEntity);
                    
                    if(!revenue.isAvailable)
                        continue;

                    if(revenue.LevelUpPrice <= bank.bankBalance)
                    {
                        bank.bankBalance -= revenue.LevelUpPrice;
                        bank.moneyView.UpdateMoneyText(bank.bankBalance);
                        revenue.level++;
                        revenue.businessView.SetLevelText(revenue.level);
                        revenue.businessView.UpdateLevelSlider(revenue.level, revenue.businessDataContainer.MaxLevel);
                        revenue.businessView.SetRevenueText(revenue.TotalRevenuePerSecond);
                        if(revenue.level >= revenue.businessDataContainer.MaxLevel)
                        {
                            revenue.businessView.lvlUpButton.interactable = false;
                        }
                        else
                        {
                            revenue.businessView.SetLevelUpPrice(revenue.LevelUpPrice);
                        }
                        if (!_saveGamePool.Value.Has(levelUpEntity))
                            _saveGamePool.Value.Add(levelUpEntity);
                    }
                }
            }

            foreach(int levelUpEntity in _levelUpFilter.Value)
            {
                _levelUpPool.Value.Del(levelUpEntity);
            }
        }
    }
}