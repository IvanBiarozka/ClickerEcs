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
        private readonly EcsPoolInject<UnlockBusinessEvent> _unlocBusinessPool = default;
        private readonly EcsPoolInject<SmallImproveBusinessEvent> _smallImproveBusinessPool = default;
        private readonly EcsPoolInject<HugeImproveBusinessEvent> _hugeImproveBusinessPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                BusinessView businessView = revenue.businessView;
   
                businessView.SetLevelText(1);
                businessView.SetRevenueText(revenue.GetTotalRevenuePerSecond());

                businessView.unlockButton.onClick.AddListener(() =>
                {
                    _unlocBusinessPool.Value.Add(entity);
                });
                businessView.smallImprovementButton.onClick.AddListener(() =>
                {
                    _smallImproveBusinessPool.Value.Add(entity);
                });
                businessView.hugeImprovementButton.onClick.AddListener(() =>
                {
                    _hugeImproveBusinessPool.Value.Add(entity);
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
            }
        }
    }
}