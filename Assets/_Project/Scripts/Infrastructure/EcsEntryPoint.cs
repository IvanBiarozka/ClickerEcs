using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;
using Voody.UniLeo.Lite;
using ClickToEarn.Systems;
using Leopotam.EcsLite.Unity.Ugui;

namespace ClickToEarn.Infrastructure
{
    public class EcsEntryPoint : MonoBehaviour
    {
        [SerializeField] private EcsUguiEmitter emitter;
        private EcsWorld _world;
        private EcsSystems _systems;

        private void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            _systems.ConvertScene();

            AddInjections();
            AddOneFrames();
            AddSystems();

            _systems.Init();
        }

        private void Update()
        {
            _systems?.Run();
        }

        private void OnDestroy()
        {
            if(_world == null || _systems == null)
            {
                return;
            }

            _systems?.Destroy();
            _systems = null;
            _world?.Destroy();
            _world = null;
        }

        private void AddSystems()
        {
            _systems.Add(new InitBusinessSystem())
                .Add(new RevenueSystem())
                .Add(new UnlockBusinessSystem())
                .Add(new ImproveBusinessSystem())
                .Add(new LevelUpBusinessSystem())
                .InjectUgui(emitter)
                .Inject();
        }

        private void AddOneFrames()
        {
            //_systems.OneFrame<UnlockBusinessEvent>();
        }

        private void AddInjections()
        {
            
        }
    }
}
