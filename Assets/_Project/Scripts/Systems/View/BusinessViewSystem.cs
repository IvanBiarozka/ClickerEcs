using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>
    /// Re-renders a business view when its entity has <see cref="BusinessChangedEvent"/>.
    /// Runs after all gameplay systems; the event itself is removed at frame end.
    /// </summary>
    public class BusinessViewSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BusinessChangedEvent, RevenueComponent, BusinessViewComponent>> _changedFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BusinessViewComponent> _viewPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _changedFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                BusinessView view = _viewPool.Value.Get(entity).view;
                BusinessDataContainer data = revenue.businessDataContainer;

                view.SetTitle(data.DisplayName);
                view.SetUnlockPrice(data.PriceToOpen);
                view.SetSmallImprovePrice(data.SmallImprovementPrice);
                view.SetHugeImprovePrice(data.HugeImprovementPrice);
                view.SetLevelUpPrice(revenue.LevelUpPrice);
                view.SetLevelText(revenue.level);
                view.SetRevenueText(revenue.TotalRevenuePerSecond);
                view.UpdateLevelSlider(revenue.level, data.MaxLevel);

                view.SetUnlocked(revenue.isAvailable);
                view.SetSmallImprovementBought(revenue.isSmallImproved);
                view.SetHugeImprovementBought(revenue.isHugeImproved);
                view.SetLevelUpAvailable(!revenue.IsMaxLevel);
                view.SetManager(revenue.hasManager, data.ManagerPrice, revenue.isAvailable);
            }
        }
    }
}
