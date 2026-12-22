using System;
using System.IO;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Services.Save;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Fresh world, temp save directory and test objects per test. Create entities
    /// first, then call <see cref="InitSystems"/> (init systems read entities in Init).
    /// </summary>
    public abstract class EcsTestBase
    {
        protected EcsWorld World;
        protected EcsSystems Systems;
        protected SaveService SaveService;
        protected TestObjects Objects;
        protected string SaveDirectory;

        [SetUp]
        public void BaseSetUp()
        {
            World = new EcsWorld();
            Objects = new TestObjects();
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
            Systems = new EcsSystems(World);
            foreach (IEcsSystem system in systems)
            {
                Systems.Add(system);
            }

            Systems.Inject(SaveService).Init();
        }

        protected int CreateBank(float balance)
        {
            int entity = World.NewEntity();
            ref BankComponent bank = ref World.GetPool<BankComponent>().Add(entity);
            bank.bankBalance = balance;
            bank.moneyView = Objects.CreateMoneyView();
            return entity;
        }

        protected int CreateBusiness(BusinessDataContainer data, bool isAvailable = true, int level = 1,
            TestBusinessView view = null)
        {
            int entity = World.NewEntity();
            ref RevenueComponent revenue = ref World.GetPool<RevenueComponent>().Add(entity);
            revenue.businessDataContainer = data;
            revenue.businessView = (view ?? Objects.CreateBusinessView()).View;
            revenue.isAvailable = isAvailable;
            revenue.level = level;
            return entity;
        }

        protected ref T Get<T>(int entity) where T : struct => ref World.GetPool<T>().Get(entity);

        protected bool Has<T>(int entity) where T : struct => World.GetPool<T>().Has(entity);

        protected void AddEvent<T>(int entity) where T : struct => World.GetPool<T>().Add(entity);
    }
}
