using System;
using ClickToEarn.Events;
using ClickToEarn.Services.Save;
using ClickToEarn.Services.Timing;
using ClickToEarn.Systems.Common;
using ClickToEarn.Systems.Gameplay;
using ClickToEarn.Systems.Input;
using ClickToEarn.Systems.Persistence;
using ClickToEarn.Systems.View;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Leopotam.EcsLite.Unity.Ugui;
using VContainer;
using VContainer.Unity;
using Voody.UniLeo.Lite;

namespace ClickToEarn.Infrastructure
{
    /// <summary>
    /// Owns the ECS world and its systems. A VContainer entry point: built in
    /// <see cref="Start"/>, run every frame in <see cref="Tick"/>, saved and destroyed
    /// in <see cref="Dispose"/> when <see cref="GameLifetimeScope"/> goes away.
    /// Services come from the container and are passed into systems via ecslite-di.
    /// </summary>
    public sealed class EcsGame : IStartable, ITickable, IDisposable
    {
        private readonly SaveService _saveService;
        private readonly ITimeService _timeService;
        private readonly EcsUguiEmitter _uguiEmitter;
        private readonly IApplicationEvents _applicationEvents;

        private EcsWorld _world;
        private EcsSystems _systems;
        private SaveGameSystem _saveGameSystem;

        [Inject]
        public EcsGame(SaveService saveService, ITimeService timeService,
            EcsUguiEmitter uguiEmitter, IApplicationEvents applicationEvents)
        {
            _saveService = saveService;
            _timeService = timeService;
            _uguiEmitter = uguiEmitter;
            _applicationEvents = applicationEvents;
        }

        public void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            _systems.ConvertScene();
            AddSystems();
            _systems.Inject(_saveService, _timeService);
            _systems.InjectUgui(_uguiEmitter);
            _systems.Init();

            _applicationEvents.Paused += OnPaused;
        }

        public void Tick()
        {
            _systems?.Run();
        }

        public void Dispose()
        {
            _applicationEvents.Paused -= OnPaused;

            if (_world == null || _systems == null)
                return;

            _systems.Destroy();
            _systems = null;
            _saveGameSystem = null;
            _world.Destroy();
            _world = null;
        }

        private void OnPaused() => _saveGameSystem?.SaveProgress();

        /// <summary>
        /// Order matters: init (load → initial render → input), gameplay, persistence,
        /// view, then one-frame event cleanup. See Docs/ProjectStructure.md.
        /// </summary>
        private void AddSystems()
        {
            _saveGameSystem = new SaveGameSystem();

            _systems
                // Init
                .Add(new LoadGameSystem())
                .Add(new InitViewsSystem())
                .Add(new BusinessInputSystem())
                // Gameplay
                .Add(new RevenueSystem())
                .Add(new UnlockBusinessSystem())
                .Add(new ImproveBusinessSystem())
                .Add(new LevelUpBusinessSystem())
                // Persistence
                .Add(_saveGameSystem)
                // View
                .Add(new BusinessViewSystem())
                .Add(new MoneyViewSystem())
                // One-frame cleanup
                .Add(new DelHereSystem<BusinessChangedEvent>())
                .Add(new DelHereSystem<BalanceChangedEvent>());
        }
    }
}
