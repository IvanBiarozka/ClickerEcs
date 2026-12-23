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
using UnityEngine;
using Voody.UniLeo.Lite;

namespace ClickToEarn.Infrastructure
{
    public class EcsEntryPoint : MonoBehaviour
    {
        [SerializeField] private EcsUguiEmitter emitter;
        private EcsWorld _world;
        private EcsSystems _systems;
        private SaveGameSystem _saveGameSystem;

        private void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            _systems.ConvertScene();

            AddSystems();
            AddInjections();
            InjectUgui();

            _systems.Init();
        }

        private void Update()
        {
            _systems?.Run();
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                _saveGameSystem?.SaveProgress();
        }

        private void OnDestroy()
        {
            if (_world == null || _systems == null)
                return;

            _systems?.Destroy();
            _systems = null;
            _saveGameSystem = null;
            _world?.Destroy();
            _world = null;
        }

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

        private void AddInjections()
        {
            _systems.Inject(new SaveService(), new UnityTimeService());
        }

        private void InjectUgui()
        {
            _systems.InjectUgui(emitter);
        }
    }
}
