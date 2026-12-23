using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>
    /// Runs once after <see cref="Systems.Persistence.LoadGameSystem"/>: marks every business and the bank
    /// as changed, so the view systems draw the initial (possibly restored) state.
    /// </summary>
    public class InitViewsSystem : IEcsInitSystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int entity in _revenueFilter.Value)
            {
                _businessChangedPool.Value.Raise(entity);
            }

            foreach (int bankEntity in _bankFilter.Value)
            {
                _balanceChangedPool.Value.Raise(bankEntity);
            }
        }
    }
}
