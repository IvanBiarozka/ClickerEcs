using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Handles <see cref="PrestigeEvent"/>: if the reset would grant at least one point, adds
    /// the points, empties the bank and returns every business to its scene start state
    /// (no level ups, improvements or managers). Lifetime earnings and points are kept.
    /// </summary>
    public class PrestigeSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<PrestigeEvent, BankComponent, PrestigeComponent>> _requestFilter = default;
        private readonly EcsFilterInject<Inc<PrestigeEvent>> _anyRequestFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent, BusinessStartStateComponent>> _businessFilter = default;
        private readonly EcsPoolInject<PrestigeEvent> _requestPool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BusinessStartStateComponent> _startStatePool = default;
        private readonly EcsPoolInject<BusinessChangedEvent> _businessChangedPool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _requestFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                long gained = EconomyFormulas.PrestigePointsFor(bank.earnedSinceReset, _config.Value.PrestigeEarningsPerPoint);
                if (gained < 1)
                    continue;

                ref PrestigeComponent prestige = ref _prestigePool.Value.Get(bankEntity);
                prestige.points += gained;
                prestige.resets++;
                bank.bankBalance = 0;
                bank.earnedSinceReset = 0;
                ResetBusinesses();

                _balanceChangedPool.Value.Raise(bankEntity);
                _saveGamePool.Value.Raise(bankEntity);
            }

            foreach (int entity in _anyRequestFilter.Value)
            {
                _requestPool.Value.Del(entity);
            }
        }

        private void ResetBusinesses()
        {
            foreach (int entity in _businessFilter.Value)
            {
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                ref BusinessStartStateComponent start = ref _startStatePool.Value.Get(entity);
                revenue.level = start.level;
                revenue.isAvailable = start.isAvailable;
                revenue.isSmallImproved = false;
                revenue.isHugeImproved = false;
                revenue.hasManager = false;
                _businessChangedPool.Value.Raise(entity);
            }
        }
    }
}
