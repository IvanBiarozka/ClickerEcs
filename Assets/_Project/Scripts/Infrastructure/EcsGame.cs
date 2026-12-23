using System;
using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using ClickToEarn.Services.Timing;
using ClickToEarn.Views;
using ClickToEarn.Systems.Persistence;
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
        private readonly GameConfig _config;
        private readonly SaveService _saveService;
        private readonly ITimeService _timeService;
        private readonly IBusinessViewFactory _businessViewFactory;
        private readonly EcsUguiEmitter _uguiEmitter;
        private readonly IApplicationEvents _applicationEvents;

        private EcsWorld _world;
        private EcsSystems _systems;
        private SaveGameSystem _saveGameSystem;

        [Inject]
        public EcsGame(GameConfig config, SaveService saveService, ITimeService timeService,
            IBusinessViewFactory businessViewFactory, EcsUguiEmitter uguiEmitter, IApplicationEvents applicationEvents)
        {
            _config = config;
            _saveService = saveService;
            _timeService = timeService;
            _businessViewFactory = businessViewFactory;
            _uguiEmitter = uguiEmitter;
            _applicationEvents = applicationEvents;
        }

        public void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            _saveGameSystem = new SaveGameSystem();
            _systems.ConvertScene();
            _systems.AddGameSystems(_saveGameSystem);
            _systems.Inject(_config, _saveService, _timeService, _businessViewFactory);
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
    }
}
