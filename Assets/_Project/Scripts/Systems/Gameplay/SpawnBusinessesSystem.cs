using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// First init system: creates one business entity per <see cref="GameConfig.Businesses"/>
    /// entry, in list order, at level 1 and unlocked if <see cref="BusinessDataContainer.IsUnlockedAtStart"/>.
    /// Cards come from <see cref="IBusinessViewFactory"/> when one is injected; without it
    /// (gameplay tests) only the entities are created.
    /// </summary>
    public class SpawnBusinessesSystem : IEcsInitSystem
    {
        private readonly EcsWorldInject _world = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BusinessViewComponent> _viewPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<IBusinessViewFactory> _viewFactory = default;

        public void Init(IEcsSystems systems)
        {
            foreach (BusinessDataContainer business in _config.Value.Businesses)
            {
                int entity = _world.Value.NewEntity();
                ref RevenueComponent revenue = ref _revenuePool.Value.Add(entity);
                revenue.businessDataContainer = business;
                revenue.level = 1;
                revenue.isAvailable = business.IsUnlockedAtStart;

                if (_viewFactory.Value != null)
                {
                    _viewPool.Value.Add(entity).view = _viewFactory.Value.Create(business);
                }
            }
        }
    }
}
