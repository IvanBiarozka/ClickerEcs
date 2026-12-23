using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using ClickToEarn.Services.Timing;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Persistence
{
    /// <summary>
    /// Raises <see cref="SaveGameEvent"/> every <see cref="GameConfig.AutosaveIntervalSeconds"/>,
    /// so passive income and manager purchases are persisted even without player actions.
    /// Runs before <see cref="SaveGameSystem"/>.
    /// </summary>
    public class AutosaveSystem : IEcsRunSystem
    {
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<SaveGameEvent> _saveGamePool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;
        private readonly EcsCustomInject<ITimeService> _time = default;

        private float _elapsed;

        public void Run(IEcsSystems systems)
        {
            _elapsed += _time.Value.DeltaTime;
            if (_elapsed < _config.Value.AutosaveIntervalSeconds)
                return;

            _elapsed = 0f;
            foreach (int bankEntity in _bankFilter.Value)
            {
                _saveGamePool.Value.Raise(bankEntity);
            }
        }
    }
}
