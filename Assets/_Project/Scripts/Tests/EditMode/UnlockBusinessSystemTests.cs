using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class UnlockBusinessSystemTests : EcsTestBase
    {
        [Test]
        public void Run_EnoughMoney_UnlocksChargesAndRaisesEvents()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 30f), isAvailable: false);
            InitSystems(new UnlockBusinessSystem());
            AddEvent<UnlockBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).isAvailable, Is.True);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(70f).Within(1e-4f));
            Assert.That(Has<BusinessChangedEvent>(business), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(business), Is.True);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_NotEnoughMoney_StaysLockedAndConsumesEvent()
        {
            int bank = CreateBank(10f);
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 30f), isAvailable: false);
            InitSystems(new UnlockBusinessSystem());
            AddEvent<UnlockBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).isAvailable, Is.False);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10f));
            Assert.That(Has<BusinessChangedEvent>(business), Is.False);
            Assert.That(Has<SaveGameEvent>(business), Is.False);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_AlreadyUnlocked_DoesNotChargeAgain()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 30f), isAvailable: true);
            InitSystems(new UnlockBusinessSystem());
            AddEvent<UnlockBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(100f));
        }
    }
}
