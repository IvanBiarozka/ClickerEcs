using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class HireManagerSystemTests : EcsTestBase
    {
        [Test]
        public void Run_EnoughMoney_HiresChargesAndRaisesEvents()
        {
            int bank = CreateBank(100);
            int business = CreateBusiness(Objects.CreateBusinessData(managerPrice: 60));
            InitSystems(new HireManagerSystem());
            AddEvent<HireManagerEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).hasManager, Is.True);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(40).Within(1e-9));
            Assert.That(Has<BusinessChangedEvent>(business), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(business), Is.True);
            Assert.That(Has<HireManagerEvent>(business), Is.False);
        }

        [Test]
        public void Run_NotEnoughMoney_NotHired()
        {
            int bank = CreateBank(10);
            int business = CreateBusiness(Objects.CreateBusinessData(managerPrice: 60));
            InitSystems(new HireManagerSystem());
            AddEvent<HireManagerEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).hasManager, Is.False);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10));
        }

        [TestCase(false, false)]
        [TestCase(true, true)]
        public void Run_LockedOrAlreadyHired_NotCharged(bool isAvailable, bool hasManager)
        {
            int bank = CreateBank(100);
            int business = CreateBusiness(Objects.CreateBusinessData(managerPrice: 60), isAvailable: isAvailable);
            Get<RevenueComponent>(business).hasManager = hasManager;
            InitSystems(new HireManagerSystem());
            AddEvent<HireManagerEvent>(business);

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(100));
        }
    }
}
