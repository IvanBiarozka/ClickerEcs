using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>Feeds current and pending prestige points to the panel every frame; the view skips unchanged values.</summary>
    public class PrestigeViewSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent, PrestigeComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<PrestigeViewComponent>> _viewFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<PrestigeViewComponent> _viewPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                long points = _prestigePool.Value.Get(bankEntity).points;
                long pending = EconomyFormulas.PrestigePointsFor(
                    _bankPool.Value.Get(bankEntity).earnedSinceReset, _config.Value.PrestigeEarningsPerPoint);

                foreach (int viewEntity in _viewFilter.Value)
                {
                    _viewPool.Value.Get(viewEntity).view.Render(points, _config.Value.PrestigeBonusPercentPerPoint, pending);
                }
            }
        }
    }
}
