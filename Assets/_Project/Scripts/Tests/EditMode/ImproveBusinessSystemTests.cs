using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class ImproveBusinessSystemTests : EcsTestBase
    {
        [Test]
        public void Run_SmallImproveWithEnoughMoney_AppliesChargesAndRaisesEvents()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(smallImprovementPrice: 40f));
            InitSystems(new ImproveBusinessSystem());
            AddEvent<SmallImproveBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).isSmallImproved, Is.True);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(60f).Within(1e-4f));
            Assert.That(Has<BusinessChangedEvent>(business), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(business), Is.True);
            Assert.That(Has<SmallImproveBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_HugeImproveWithEnoughMoney_AppliesAndCharges()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(hugeImprovementPrice: 90f));
            InitSystems(new ImproveBusinessSystem());
            AddEvent<HugeImproveBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).isHugeImproved, Is.True);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10f).Within(1e-4f));
            Assert.That(Has<HugeImproveBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_NotEnoughMoney_NothingApplied()
        {
            int bank = CreateBank(10f);
            int business = CreateBusiness(Objects.CreateBusinessData(smallImprovementPrice: 40f));
            InitSystems(new ImproveBusinessSystem());
            AddEvent<SmallImproveBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).isSmallImproved, Is.False);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10f));
            Assert.That(Has<SaveGameEvent>(business), Is.False);
        }

        [Test]
        public void Run_AlreadyImproved_NotChargedAgain()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(smallImprovementPrice: 40f));
            Get<RevenueComponent>(business).isSmallImproved = true;
            InitSystems(new ImproveBusinessSystem());
            AddEvent<SmallImproveBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(100f));
        }

        [Test]
        public void Run_BothImprovementsSameFrame_AppliesBothWithSingleSaveEvent()
        {
            int bank = CreateBank(1000f);
            int business = CreateBusiness(Objects.CreateBusinessData(smallImprovementPrice: 40f, hugeImprovementPrice: 90f));
            InitSystems(new ImproveBusinessSystem());
            AddEvent<SmallImproveBusinessEvent>(business);
            AddEvent<HugeImproveBusinessEvent>(business);

            Assert.DoesNotThrow(() => Systems.Run());

            ref RevenueComponent revenue = ref Get<RevenueComponent>(business);
            Assert.That(revenue.isSmallImproved && revenue.isHugeImproved, Is.True);
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(870f).Within(1e-4f));
            Assert.That(Has<SaveGameEvent>(business), Is.True);
        }
    }
}
