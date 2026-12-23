using System;
using System.IO;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using ClickToEarn.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Fresh world, temp save directory, fake time and test objects per test. Create
    /// entities first, then call <see cref="InitSystems"/> (init systems read entities in Init).
    /// Gameplay tests need no views; attach them only when testing view/input systems.
    /// </summary>
    public abstract class EcsTestBase
    {
        protected EcsWorld World;
        protected EcsSystems Systems;
        protected SaveService SaveService;
        protected FakeTimeService TimeService;
        protected GameConfig Config;
        /// <summary>Optional; injected into systems only when set.</summary>
        protected IBusinessViewFactory ViewFactory;
        protected TestObjects Objects;
        protected string SaveDirectory;

        [SetUp]
        public void BaseSetUp()
        {
            World = new EcsWorld();
            Objects = new TestObjects();
            TimeService = new FakeTimeService();
            ViewFactory = null;
            Config = Objects.CreateGameConfig();
            SaveDirectory = Path.Combine(Path.GetTempPath(), "ClickToEarnTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(SaveDirectory);
            SaveService = new SaveService(SaveDirectory);
        }

        [TearDown]
        public void BaseTearDown()
        {
            Systems?.Destroy();
            Systems = null;
            World?.Destroy();
            World = null;
            Objects.DestroyAll();

            if (Directory.Exists(SaveDirectory))
                Directory.Delete(SaveDirectory, true);
        }

        protected void InitSystems(params IEcsSystem[] systems)
        {
            InitSystems(ecsSystems =>
            {
                foreach (IEcsSystem system in systems)
                {
                    ecsSystems.Add(system);
                }
            });
        }

        protected void InitSystems(Action<IEcsSystems> addSystems)
        {
            Systems = new EcsSystems(World);
            addSystems(Systems);
            if (ViewFactory != null)
                Systems.Inject(Config, SaveService, TimeService, ViewFactory);
            else
                Systems.Inject(Config, SaveService, TimeService);
            Systems.Init();
        }

        protected int CreateBank(double balance)
        {
            int entity = World.NewEntity();
            World.GetPool<BankComponent>().Add(entity).bankBalance = balance;
            return entity;
        }

        protected int CreateBusiness(BusinessDataContainer data, bool isAvailable = true, int level = 1)
        {
            int entity = World.NewEntity();
            ref RevenueComponent revenue = ref World.GetPool<RevenueComponent>().Add(entity);
            revenue.businessDataContainer = data;
            revenue.isAvailable = isAvailable;
            revenue.level = level;
            return entity;
        }

        protected TestBusinessView AttachBusinessView(int businessEntity)
        {
            TestBusinessView view = Objects.CreateBusinessView();
            World.GetPool<BusinessViewComponent>().Add(businessEntity).view = view.View;
            return view;
        }

        protected MoneyView AttachMoneyView(int bankEntity)
        {
            MoneyView view = Objects.CreateMoneyView();
            World.GetPool<MoneyViewComponent>().Add(bankEntity).view = view;
            return view;
        }

        protected ref PrestigeComponent AddPrestige(int bankEntity, long points = 0)
        {
            ref PrestigeComponent prestige = ref World.GetPool<PrestigeComponent>().Add(bankEntity);
            prestige.points = points;
            return ref prestige;
        }

        protected TestPrestigeView AttachPrestigeView()
        {
            TestPrestigeView view = Objects.CreatePrestigeView();
            World.GetPool<PrestigeViewComponent>().Add(World.NewEntity()).view = view.View;
            return view;
        }

        protected TestOfflineIncomeView AttachOfflineIncomeView()
        {
            TestOfflineIncomeView view = Objects.CreateOfflineIncomeView();
            World.GetPool<OfflineIncomeViewComponent>().Add(World.NewEntity()).view = view.View;
            return view;
        }

        protected ref T Get<T>(int entity) where T : struct => ref World.GetPool<T>().Get(entity);

        protected bool Has<T>(int entity) where T : struct => World.GetPool<T>().Has(entity);

        protected void AddEvent<T>(int entity) where T : struct => World.GetPool<T>().Add(entity);
    }
}
