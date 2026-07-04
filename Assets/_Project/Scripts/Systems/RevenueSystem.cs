using ClickToEarn.Components;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems
{
    public class RevenueSystem : IEcsInitSystem, IEcsRunSystem
    {
        /// <summary>
        /// Manual injection
        /// </summary>
        //private readonly EcsWorld _world = null;
        //private EcsFilter _filter = null;
        //private EcsPool<RevenueComponent> _revenuePool = null;

        /// <summary>
        /// Auto-injection with UniLeo
        /// </summary>
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;

        
        public void Init(IEcsSystems systems)
        {
            // for manual injection
            //
            //_filter = _world.Filter<RevenueComponent>().End();
            //_revenuePool = _world.GetPool<RevenueComponent>();
            foreach (int entity in _revenueFilter.Value)
            {
                ref readonly RevenueComponent revenueComponent = ref _revenuePool.Value.Get(entity);
                var view = revenueComponent.businessView;

                if (revenueComponent.IsAvailable)
                {
                    view.UnlockBusiness();
                }
                else
                {
                    SetupUnlockListener(entity, view);
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenueComponent = ref _revenuePool.Value.Get(entity);
                if (revenueComponent.IsAvailable)
                    revenueComponent.businessView.UpdateRevenueText(revenueComponent.revenuePerSecond);
            }
        }

        private void SetupUnlockListener(int entity, BusinessView view)
        {
            view.unlockButton.onClick.AddListener(() =>
            {
                ref RevenueComponent revenueComponent = ref _revenuePool.Value.Get(entity);
                revenueComponent.IsAvailable = true;
                view.UnlockBusiness();
            });
        }
    }
}