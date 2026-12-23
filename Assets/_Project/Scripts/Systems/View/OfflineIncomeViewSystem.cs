using ClickToEarn.Components;
using ClickToEarn.Events;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>Shows the "while you were away" popup for <see cref="OfflineIncomeEarnedEvent"/>.</summary>
    public class OfflineIncomeViewSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<OfflineIncomeEarnedEvent>> _earnedFilter = default;
        private readonly EcsFilterInject<Inc<OfflineIncomeViewComponent>> _viewFilter = default;
        private readonly EcsPoolInject<OfflineIncomeEarnedEvent> _earnedPool = default;
        private readonly EcsPoolInject<OfflineIncomeViewComponent> _viewPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int earnedEntity in _earnedFilter.Value)
            {
                ref OfflineIncomeEarnedEvent earned = ref _earnedPool.Value.Get(earnedEntity);
                foreach (int viewEntity in _viewFilter.Value)
                {
                    _viewPool.Value.Get(viewEntity).view.Show(earned.amount, earned.seconds);
                }
            }
        }
    }
}
