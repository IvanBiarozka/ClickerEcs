using System;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class OfflineIncomeSystemTests : EcsTestBase
    {
        private int CreateBankSavedAgo(double balance, TimeSpan ago)
        {
            int bank = CreateBank(balance);
            World.GetPool<LastSaveTimeComponent>().Add(bank).ticks = (TimeService.UtcNow - ago).Ticks;
            return bank;
        }

        [Test]
        public void Init_AwayOneHour_CreditsRevenueTimesSeconds()
        {
            int bank = CreateBankSavedAgo(5, TimeSpan.FromHours(1));
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 2), isAvailable: true);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 100), isAvailable: false);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(5 + 2 * 3600).Within(1e-6));
            ref OfflineIncomeEarnedEvent earned = ref Get<OfflineIncomeEarnedEvent>(bank);
            Assert.That(earned.amount, Is.EqualTo(7200).Within(1e-6));
            Assert.That(earned.seconds, Is.EqualTo(3600).Within(1e-6));
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(bank), Is.True);
        }

        [Test]
        public void Init_WithPrestigePoints_AppliesBonus()
        {
            TestObjects.SetConfigValue(Config, nameof(GameConfig.PrestigeBonusPercentPerPoint), 100f);
            int bank = CreateBankSavedAgo(0, TimeSpan.FromMinutes(10));
            AddPrestige(bank, points: 1);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(2 * 600).Within(1e-6));
            Assert.That(Get<BankComponent>(bank).earnedSinceReset, Is.EqualTo(2 * 600).Within(1e-6));
        }

        [Test]
        public void Init_AwayLongerThanCap_PaysOnlyCap()
        {
            TestObjects.SetConfigValue(Config, nameof(GameConfig.OfflineIncomeMaxHours), 2f);
            int bank = CreateBankSavedAgo(0, TimeSpan.FromDays(3));
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(2 * 3600).Within(1e-6));
            Assert.That(Get<OfflineIncomeEarnedEvent>(bank).seconds, Is.EqualTo(2 * 3600).Within(1e-6));
        }

        [Test]
        public void Init_AwayLessThanMinimum_PaysNothing()
        {
            TestObjects.SetConfigValue(Config, nameof(GameConfig.OfflineIncomeMinSeconds), 60f);
            int bank = CreateBankSavedAgo(0, TimeSpan.FromSeconds(30));
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(0));
            Assert.That(Has<OfflineIncomeEarnedEvent>(bank), Is.False);
        }

        [Test]
        public void Init_ClockWentBack_PaysNothing()
        {
            int bank = CreateBankSavedAgo(0, TimeSpan.FromHours(-3));
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(0));
        }

        [Test]
        public void Init_NoPreviousSave_PaysNothing()
        {
            int bank = CreateBank(0);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(0));
            Assert.That(Has<OfflineIncomeEarnedEvent>(bank), Is.False);
        }

        [Test]
        public void Init_NoUnlockedBusinesses_ShowsNoPopup()
        {
            int bank = CreateBankSavedAgo(0, TimeSpan.FromHours(1));
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: false);

            InitSystems(new OfflineIncomeSystem());

            Assert.That(Has<OfflineIncomeEarnedEvent>(bank), Is.False);
        }
    }
}
