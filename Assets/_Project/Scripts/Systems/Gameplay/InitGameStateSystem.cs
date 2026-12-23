using ClickToEarn.Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// First init system: adds runtime-only components that the scene does not provide —
    /// <see cref="PrestigeComponent"/> and <see cref="DailyRewardComponent"/> on the bank and <see cref="BusinessStartStateComponent"/>
    /// (a copy of the spawned values) on every business. Must run after spawning and before loading the save.
    /// </summary>
    public class InitGameStateSystem : IEcsInitSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>, Exc<PrestigeComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>, Exc<BusinessStartStateComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<DailyRewardComponent> _dailyRewardPool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BusinessStartStateComponent> _startStatePool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                _prestigePool.Value.Add(bankEntity);
                _dailyRewardPool.Value.Add(bankEntity);
            }

            foreach (int entity in _revenueFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                ref BusinessStartStateComponent start = ref _startStatePool.Value.Add(entity);
                start.level = revenue.level;
                start.isAvailable = revenue.isAvailable;
            }
        }
    }
}
