using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using ClickToEarn.Services.Timing;
using ClickToEarn.Views;
using Leopotam.EcsLite.Unity.Ugui;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ClickToEarn.Infrastructure
{
    /// <summary>
    /// Composition root of the Main scene: registers app-level services and starts
    /// <see cref="EcsGame"/> as an entry point. Inside the ECS world, systems still get
    /// their dependencies through ecslite-di.
    /// </summary>
    public sealed class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private EcsUguiEmitter emitter;
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private BusinessView businessPrefab;
        [SerializeField] private RectTransform businessContainer;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(gameConfig);
            builder.RegisterInstance(new SaveService());
            builder.Register<ITimeService, UnityTimeService>(Lifetime.Singleton);
            builder.RegisterComponent(emitter);
            builder.RegisterInstance<IBusinessViewFactory>(new BusinessViewFactory(businessPrefab, businessContainer));
            builder.RegisterComponentOnNewGameObject<ApplicationEvents>(Lifetime.Singleton, nameof(ApplicationEvents))
                .UnderTransform(transform)
                .As<IApplicationEvents>();

            builder.RegisterEntryPoint<EcsGame>();

#if DEVELOPMENT_BUILD && !UNITY_EDITOR
            builder.RegisterEntryPoint<FrameAllocationMonitor>();
#endif
        }
    }
}
