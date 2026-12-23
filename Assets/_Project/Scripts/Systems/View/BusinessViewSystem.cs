using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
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
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        public void Run(IEcsSystems systems)
        {
            double multiplier = 1.0;
            foreach (int bankEntity in _bankFilter.Value)
            {
                multiplier = IncomeQueries.PrestigeMultiplier(bankEntity, _prestigePool.Value, _config.Value);
            }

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
                view.SetRevenueText(revenue.TotalRevenuePerSecond * multiplier);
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
