using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class RevenueSystemTests : EcsTestBase
    {
        [Test]
        public void Run_CreditsUnlockedBusinessesForDeltaTime()
        {
            int bank = CreateBank(0f);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 2f), isAvailable: true, level: 3);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 5f), isAvailable: true, level: 1);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 100f), isAvailable: false);
            TimeService.DeltaTime = 0.5f;
            InitSystems(new RevenueSystem());

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo((6f + 5f) * 0.5f).Within(1e-4f));
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
        }

        [Test]
        public void Run_WithPrestigePoints_AppliesBonusAndTracksTotals()
        {
            TestObjects.SetConfigValue(Config, nameof(ClickToEarn.Data.GameConfig.PrestigeBonusPercentPerPoint), 10f);
            int bank = CreateBank(0);
            AddPrestige(bank, points: 5);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 2), isAvailable: true);
            TimeService.DeltaTime = 1f;
            InitSystems(new RevenueSystem());

            Systems.Run();

            ref BankComponent bankComponent = ref Get<BankComponent>(bank);
            Assert.That(bankComponent.bankBalance, Is.EqualTo(2 * 1.5).Within(1e-6));
            Assert.That(bankComponent.totalEarned, Is.EqualTo(3).Within(1e-6));
            Assert.That(bankComponent.earnedSinceReset, Is.EqualTo(3).Within(1e-6));
        }

        [Test]
        public void Run_NoUnlockedBusinesses_BalanceUnchangedAndNoEvent()
        {
            int bank = CreateBank(42f);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 100f), isAvailable: false);
            InitSystems(new RevenueSystem());

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(42f));
            Assert.That(Has<BalanceChangedEvent>(bank), Is.False);
        }
    }
}
