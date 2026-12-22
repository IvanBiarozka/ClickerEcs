using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems
{
    public class InitBusinessSystem : IEcsInitSystem, IEcsDestroySystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<UnlockBusinessEvent> _unlockBusinessPool = default;
        private readonly EcsPoolInject<SmallImproveBusinessEvent> _smallImproveBusinessPool = default;
        private readonly EcsPoolInject<HugeImproveBusinessEvent> _hugeImproveBusinessPool = default;
        private readonly EcsPoolInject<LevelUpBusinessEvent> _levelUpPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref readonly RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                BusinessView businessView = revenue.businessView;
   
                businessView.SetSmallImprovePrice(revenue.businessDataContainer.SmallImprovementPrice);
                businessView.SetHugeImprovePrice(revenue.businessDataContainer.HugeImprovementPrice);
                businessView.SetUnlockPrice(revenue.businessDataContainer.PriceToOpen);
                businessView.SetLevelUpPrice(revenue.LevelUpPrice);
                businessView.SetLevelText(revenue.level);
                businessView.SetRevenueText(revenue.TotalRevenuePerSecond);
                businessView.UpdateLevelSlider(revenue.level, revenue.businessDataContainer.MaxLevel);

                // Reflect state that may have been restored from a save file.
                if (revenue.isSmallImproved)
                {
                    businessView.BuySmallImprovement();
                }
                if (revenue.isHugeImproved)
                {
                    businessView.BuyHugeImprovement();
                }
                if (revenue.level >= revenue.businessDataContainer.MaxLevel)
                {
                    businessView.lvlUpButton.interactable = false;
                }

                businessView.unlockButton.onClick.AddListener(() =>
                {
                    if (!_unlockBusinessPool.Value.Has(entity))
                        _unlockBusinessPool.Value.Add(entity);
                });
                businessView.smallImprovementButton.onClick.AddListener(() =>
                {
                    if (!_smallImproveBusinessPool.Value.Has(entity))
                        _smallImproveBusinessPool.Value.Add(entity);
                });
                businessView.hugeImprovementButton.onClick.AddListener(() =>
                {
                    if (!_hugeImproveBusinessPool.Value.Has(entity))
                        _hugeImproveBusinessPool.Value.Add(entity);
                });
                businessView.lvlUpButton.onClick.AddListener(() =>
                {
                    if (!_levelUpPool.Value.Has(entity))
                        _levelUpPool.Value.Add(entity);
                });
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                revenue.businessView.unlockButton.onClick.RemoveAllListeners();
                revenue.businessView.smallImprovementButton.onClick.RemoveAllListeners();
                revenue.businessView.hugeImprovementButton.onClick.RemoveAllListeners();
                revenue.businessView.lvlUpButton.onClick.RemoveAllListeners();
            }
        }
    }
}