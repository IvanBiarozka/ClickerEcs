using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class ManagerSystemTests : EcsTestBase
    {
        private int CreateManagedBusiness(int level = 1, int maxLevel = 10, bool isAvailable = true)
        {
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 10, priceGrowth: 2, maxLevel: maxLevel),
                isAvailable: isAvailable, level: level);
            Get<RevenueComponent>(business).hasManager = true;
            return business;
        }

        [Test]
        public void Run_Affordable_BuysOneLevelPerFrameWithoutSaving()
        {
            int bank = CreateBank(1000);
            int business = CreateManagedBusiness(level: 1);
            InitSystems(new ManagerSystem());

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(2));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(1000 - 20).Within(1e-9));
            Assert.That(Has<BusinessChangedEvent>(business), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(business), Is.False);
        }

        [Test]
        public void Run_NotAffordable_DoesNothing()
        {
            int bank = CreateBank(5);
            int business = CreateManagedBusiness();
            InitSystems(new ManagerSystem());

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(1));
            Assert.That(Has<BalanceChangedEvent>(bank), Is.False);
        }

        [Test]
        public void Run_WithoutManager_DoesNothing()
        {
            int bank = CreateBank(1000);
            int business = CreateBusiness(Objects.CreateBusinessData());
            InitSystems(new ManagerSystem());

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(1));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(1000));
        }

        [Test]
        public void Run_AtMaxLevel_StopsBuying()
        {
            int bank = CreateBank(1e9);
            int business = CreateManagedBusiness(level: 3, maxLevel: 3);
            InitSystems(new ManagerSystem());

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(3));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(1e9));
        }
    }
}
