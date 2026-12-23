using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Input
{
    /// <summary>
    /// Turns business button clicks into request events on the business entity.
    /// The only place that subscribes to uGUI; gameplay systems never see buttons.
    /// </summary>
    public class BusinessInputSystem : IEcsInitSystem, IEcsDestroySystem
    {
        private readonly EcsFilterInject<Inc<BusinessViewComponent>> _viewFilter = default;
        private readonly EcsPoolInject<BusinessViewComponent> _viewPool = default;
        private readonly EcsPoolInject<UnlockBusinessEvent> _unlockBusinessPool = default;
        private readonly EcsPoolInject<SmallImproveBusinessEvent> _smallImproveBusinessPool = default;
        private readonly EcsPoolInject<HugeImproveBusinessEvent> _hugeImproveBusinessPool = default;
        private readonly EcsPoolInject<LevelUpBusinessEvent> _levelUpPool = default;
        private readonly EcsPoolInject<HireManagerEvent> _hireManagerPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int entity in _viewFilter.Value)
            {
                BusinessView view = _viewPool.Value.Get(entity).view;

                view.unlockButton.onClick.AddListener(() => _unlockBusinessPool.Value.Raise(entity));
                view.smallImprovementButton.onClick.AddListener(() => _smallImproveBusinessPool.Value.Raise(entity));
                view.hugeImprovementButton.onClick.AddListener(() => _hugeImproveBusinessPool.Value.Raise(entity));
                view.lvlUpButton.onClick.AddListener(() => _levelUpPool.Value.Raise(entity));
                view.HireManagerButton.onClick.AddListener(() => _hireManagerPool.Value.Raise(entity));
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            foreach (int entity in _viewFilter.Value)
            {
                BusinessView view = _viewPool.Value.Get(entity).view;
                view.unlockButton.onClick.RemoveAllListeners();
                view.smallImprovementButton.onClick.RemoveAllListeners();
                view.hugeImprovementButton.onClick.RemoveAllListeners();
                view.lvlUpButton.onClick.RemoveAllListeners();
                view.HireManagerButton.onClick.RemoveAllListeners();
            }
        }
    }
}
