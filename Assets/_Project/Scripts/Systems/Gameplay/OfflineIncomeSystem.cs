using System;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Services.Timing;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>
    /// Runs once after <see cref="Persistence.LoadGameSystem"/>: credits the income the player
    /// would have earned since the last save (capped by <see cref="GameConfig.OfflineIncomeMaxHours"/>,
    /// ignored below <see cref="GameConfig.OfflineIncomeMinSeconds"/> or if the clock went back),
    /// raises <see cref="OfflineIncomeEarnedEvent"/> for the popup and saves at once, so a
    /// restart does not pay the same period twice.
    /// </summary>
    public class OfflineIncomeSystem : IEcsInitSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent, LastSaveTimeComponent>> _bankFilter = default;
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<LastSaveTimeComponent> _lastSaveTimePool = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<PrestigeComponent> _prestigePool = default;
        private readonly EcsPoolInject<OfflineIncomeEarnedEvent> _offlineIncomePool = default;
        private readonly EcsPoolInject<BalanceChangedEvent> _balanceChangedPool = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                long lastSaveTicks = _lastSaveTimePool.Value.Get(bankEntity).ticks;
                if (lastSaveTicks <= 0)
                    continue;

                double seconds = (double)(_time.Value.UtcNow.Ticks - lastSaveTicks) / TimeSpan.TicksPerSecond;
                if (seconds < _config.Value.OfflineIncomeMinSeconds)
                    continue;

                seconds = Math.Min(seconds, _config.Value.OfflineIncomeMaxHours * 3600.0);
                double income = IncomeQueries.TotalRevenuePerSecond(_revenueFilter.Value, _revenuePool.Value)
                    * IncomeQueries.PrestigeMultiplier(bankEntity, _prestigePool.Value, _config.Value)
                    * seconds;
                if (income <= 0)
                    continue;

                IncomeQueries.Credit(ref _bankPool.Value.Get(bankEntity), income);
                ref OfflineIncomeEarnedEvent earned = ref _offlineIncomePool.Value.Add(bankEntity);
                earned.amount = income;
                earned.seconds = seconds;
                _balanceChangedPool.Value.Raise(bankEntity);
                _saveGamePool.Value.Raise(bankEntity);
            }
        }
    }
}
