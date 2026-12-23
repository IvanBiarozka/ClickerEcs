using ClickToEarn.Components;
using ClickToEarn.Events;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>Updates the money label when the bank has <see cref="BalanceChangedEvent"/>.</summary>
    public class MoneyViewSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BalanceChangedEvent, BankComponent, MoneyViewComponent>> _changedFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<MoneyViewComponent> _viewPool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _changedFilter.Value)
            {
                _viewPool.Value.Get(entity).view.UpdateMoneyText(_bankPool.Value.Get(entity).bankBalance);
            }
        }
    }
}
