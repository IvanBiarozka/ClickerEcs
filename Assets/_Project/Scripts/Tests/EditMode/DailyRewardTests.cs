using System;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using ClickToEarn.Systems.Input;
using ClickToEarn.Systems.View;
using NUnit.Framework;
using TMPro;
using UnityEngine.UI;

namespace ClickToEarn.Tests.EditMode
{
    public class DailyRewardTests : EcsTestBase
    {
        private static readonly DateTime Now = new DateTime(2026, 6, 10, 15, 30, 0, DateTimeKind.Utc);

        private static long Ticks(DateTime time) => time.Ticks;

        [SetUp]
        public void SetUp()
        {
            TimeService.UtcNow = Now;
            TestObjects.SetConfigValue(Config, nameof(GameConfig.DailyRewardRevenueMinutes), 30f);
            TestObjects.SetConfigValue(Config, nameof(GameConfig.DailyRewardMinimum), 100f);
            TestObjects.SetConfigValue(Config, nameof(GameConfig.DailyRewardMaxStreak), 7f);
        }

        // --- Rules ---

        [Test]
        public void Rules_NeverClaimed_AvailableWithStreakOne()
        {
            Assert.That(DailyRewardRules.IsAvailable(0, Now), Is.True);
            Assert.That(DailyRewardRules.NextStreak(0, 0, Now, 7), Is.EqualTo(1));
        }

        [Test]
        public void Rules_ClaimedToday_NotAvailable()
        {
            Assert.That(DailyRewardRules.IsAvailable(Ticks(Now.Date.AddHours(1)), Now), Is.False);
        }

        [Test]
        public void Rules_ClaimedYesterday_StreakGrowsUpToCap()
        {
            long yesterday = Ticks(Now.AddDays(-1));
            Assert.That(DailyRewardRules.IsAvailable(yesterday, Now), Is.True);
            Assert.That(DailyRewardRules.NextStreak(yesterday, 3, Now, 7), Is.EqualTo(4));
            Assert.That(DailyRewardRules.NextStreak(yesterday, 7, Now, 7), Is.EqualTo(7));
        }

        [Test]
        public void Rules_MissedADay_StreakResets()
        {
            Assert.That(DailyRewardRules.NextStreak(Ticks(Now.AddDays(-2)), 5, Now, 7), Is.EqualTo(1));
        }

        [Test]
        public void Rules_RewardIsMaxOfMinimumAndRevenueTimesStreak()
        {
            Assert.That(DailyRewardRules.Reward(1, 30, 100, 1), Is.EqualTo(1800));
            Assert.That(DailyRewardRules.Reward(0.01, 30, 100, 3), Is.EqualTo(300));
        }

        [Test]
        public void Rules_TimeUntilNext_IsUntilUtcMidnight()
        {
            Assert.That(DailyRewardRules.TimeUntilNext(Now), Is.EqualTo(TimeSpan.FromHours(8.5)));
        }

        // --- System ---

        private int CreateBankWithDaily(double balance, long lastClaimTicks = 0, int streak = 0)
        {
            int bank = CreateBank(balance);
            ref DailyRewardComponent daily = ref World.GetPool<DailyRewardComponent>().Add(bank);
            daily.lastClaimTicks = lastClaimTicks;
            daily.streak = streak;
            return bank;
        }

        [Test]
        public void System_Available_CreditsRewardAdvancesStreakAndSaves()
        {
            int bank = CreateBankWithDaily(10, Ticks(Now.AddDays(-1)), streak: 2);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1), isAvailable: true);
            InitSystems(new DailyRewardSystem());
            AddEvent<ClaimDailyRewardEvent>(bank);

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10 + 1800 * 3).Within(1e-6));
            Assert.That(Get<BankComponent>(bank).totalEarned, Is.EqualTo(0), "Rewards are not business earnings.");
            ref DailyRewardComponent daily = ref Get<DailyRewardComponent>(bank);
            Assert.That(daily.streak, Is.EqualTo(3));
            Assert.That(daily.lastClaimTicks, Is.EqualTo(Now.Ticks));
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
            Assert.That(Has<SaveGameEvent>(bank), Is.True);
            Assert.That(Has<ClaimDailyRewardEvent>(bank), Is.False);
        }

        [Test]
        public void System_AlreadyClaimedToday_NothingHappens()
        {
            int bank = CreateBankWithDaily(10, Ticks(Now.AddHours(-1)), streak: 4);
            InitSystems(new DailyRewardSystem());
            AddEvent<ClaimDailyRewardEvent>(bank);

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(10));
            Assert.That(Get<DailyRewardComponent>(bank).streak, Is.EqualTo(4));
            Assert.That(Has<ClaimDailyRewardEvent>(bank), Is.False);
        }

        // --- View & input ---

        [Test]
        public void ViewSystem_Available_ShowsDayAndReward()
        {
            CreateBankWithDaily(0);
            World.GetPool<DailyRewardViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateDailyRewardView(out Button button, out TextMeshProUGUI text);
            InitSystems(new DailyRewardViewSystem());

            Systems.Run();

            Assert.That(text.text, Does.Contain("Day 1: +100.0$"));
            Assert.That(button.interactable, Is.True);
        }

        [Test]
        public void ViewSystem_Claimed_ShowsCountdownAndDisablesButton()
        {
            CreateBankWithDaily(0, Ticks(Now.AddHours(-1)), streak: 1);
            World.GetPool<DailyRewardViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateDailyRewardView(out Button button, out TextMeshProUGUI text);
            InitSystems(new DailyRewardViewSystem());

            Systems.Run();

            Assert.That(text.text, Does.Contain("8h 30m"));
            Assert.That(button.interactable, Is.False);
        }

        [Test]
        public void InputSystem_Click_RaisesClaimOnBank()
        {
            int bank = CreateBankWithDaily(0);
            World.GetPool<DailyRewardViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateDailyRewardView(out Button button, out _);
            InitSystems(new DailyRewardInputSystem());

            button.onClick.Invoke();

            Assert.That(Has<ClaimDailyRewardEvent>(bank), Is.True);
        }
    }
}
