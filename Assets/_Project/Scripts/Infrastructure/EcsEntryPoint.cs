using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;
using Voody.UniLeo.Lite;
using ClickToEarn.Systems;

namespace ClickToEarn.Infrastructure
{
    public class EcsEntryPoint : MonoBehaviour
    {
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
            _systems.Add(new RevenueSystem())
                .Inject();
        }

        private void AddOneFrames()
        {
            
        }

        private void AddInjections()
        {
            
        }
    }
}
