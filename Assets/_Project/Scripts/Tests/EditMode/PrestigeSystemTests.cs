using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class PrestigeSystemTests : EcsTestBase
    {
        [SetUp]
        public void SetUp()
        {
            TestObjects.SetConfigValue(Config, nameof(GameConfig.PrestigeEarningsPerPoint), 1000f);
        }

        [Test]
        public void Run_EnoughEarned_GrantsPointsAndResetsRun()
        {
            int bank = CreateBank(5000);
            Get<BankComponent>(bank).earnedSinceReset = 9000;
            Get<BankComponent>(bank).totalEarned = 9500;
            AddPrestige(bank, points: 2);
            int business = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 7);
            ref RevenueComponent revenue = ref Get<RevenueComponent>(business);
            revenue.isSmallImproved = true;
            revenue.isHugeImproved = true;
            revenue.hasManager = true;
            ref BusinessStartStateComponent start = ref World.GetPool<BusinessStartStateComponent>().Add(business);
            start.level = 1;
            start.isAvailable = false;
            InitSystems(new PrestigeSystem());
            AddEvent<PrestigeEvent>(bank);

            Systems.Run();

            ref PrestigeComponent prestige = ref Get<PrestigeComponent>(bank);
            Assert.That(prestige.points, Is.EqualTo(2 + 3));
            Assert.That(prestige.resets, Is.EqualTo(1));
            ref BankComponent bankComponent = ref Get<BankComponent>(bank);
            Assert.That(bankComponent.bankBalance, Is.EqualTo(0));
            Assert.That(bankComponent.earnedSinceReset, Is.EqualTo(0));
            Assert.That(bankComponent.totalEarned, Is.EqualTo(9500), "Lifetime earnings survive prestige.");

            revenue = ref Get<RevenueComponent>(business);
            Assert.That(revenue.level, Is.EqualTo(1));
            Assert.That(revenue.isAvailable, Is.False);
            Assert.That(revenue.isSmallImproved || revenue.isHugeImproved || revenue.hasManager, Is.False);
            Assert.That(Has<BusinessChangedEvent>(business), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(bank), Is.True);
            Assert.That(Has<PrestigeEvent>(bank), Is.False);
        }

        [Test]
        public void Run_NotEnoughEarned_NothingHappens()
        {
            int bank = CreateBank(500);
            Get<BankComponent>(bank).earnedSinceReset = 900;
            AddPrestige(bank);
            InitSystems(new PrestigeSystem());
            AddEvent<PrestigeEvent>(bank);

            Systems.Run();

            Assert.That(Get<PrestigeComponent>(bank).points, Is.EqualTo(0));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(500));
            Assert.That(Has<PrestigeEvent>(bank), Is.False);
        }
    }
}
