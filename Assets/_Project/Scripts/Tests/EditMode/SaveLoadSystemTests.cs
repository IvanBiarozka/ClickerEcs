using System.IO;
using System.Text.RegularExpressions;
using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Services.Save;
using ClickToEarn.Systems.Persistence;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ClickToEarn.Tests.EditMode
{
    public class SaveLoadSystemTests : EcsTestBase
    {
        private string SaveFilePath => Path.Combine(SaveDirectory, SaveService.FileName);

        [Test]
        public void SaveGameSystem_Run_WithoutEvent_DoesNotWrite()
        {
            CreateBank(10f);
            CreateBusiness(Objects.CreateBusinessData());
            InitSystems(new SaveGameSystem());

            Systems.Run();

            Assert.That(File.Exists(SaveFilePath), Is.False);
        }

        [Test]
        public void SaveGameSystem_Run_WithEvent_WritesSnapshotAndConsumesEvent()
        {
            CreateBank(55f);
            int first = CreateBusiness(Objects.CreateBusinessData(id: "coffee"), isAvailable: true, level: 3);
            CreateBusiness(Objects.CreateBusinessData(id: "bakery"), isAvailable: false, level: 1);
            Get<RevenueComponent>(first).isSmallImproved = true;
            Get<RevenueComponent>(first).hasManager = true;
            InitSystems(new SaveGameSystem());
            AddEvent<SaveGameEvent>(first);

            Systems.Run();

            GameSaveData save = SaveService.Load();
            Assert.That(save, Is.Not.Null);
            Assert.That(save.bankBalance, Is.EqualTo(55f));
            Assert.That(save.businesses.Length, Is.EqualTo(2));
            Assert.That(save.businesses[0].id, Is.EqualTo("coffee"));
            Assert.That(save.businesses[1].id, Is.EqualTo("bakery"));
            Assert.That(save.businesses[0].level, Is.EqualTo(3));
            Assert.That(save.businesses[0].isAvailable, Is.True);
            Assert.That(save.businesses[0].isSmallImproved, Is.True);
            Assert.That(save.businesses[0].hasManager, Is.True);
            Assert.That(save.businesses[1].isAvailable, Is.False);
            Assert.That(Has<SaveGameEvent>(first), Is.False);
        }

        [Test]
        public void SaveGameSystem_SaveProgress_WritesImmediately()
        {
            CreateBank(7f);
            CreateBusiness(Objects.CreateBusinessData());
            SaveGameSystem system = new SaveGameSystem();
            InitSystems(system);

            system.SaveProgress();

            Assert.That(SaveService.Load().bankBalance, Is.EqualTo(7f));
        }

        [Test]
        public void LoadGameSystem_Init_MatchesBusinessesById_RegardlessOfOrder()
        {
            SaveService.Save(new GameSaveData
            {
                bankBalance = 50f,
                businesses = new[]
                {
                    new BusinessSaveData { id = "bakery", level = 2, isAvailable = true },
                    new BusinessSaveData { id = "coffee", level = 4, isAvailable = true, isSmallImproved = true, hasManager = true }
                }
            });
            CreateBank(0f);
            int coffee = CreateBusiness(Objects.CreateBusinessData(id: "coffee"), isAvailable: false);
            int bakery = CreateBusiness(Objects.CreateBusinessData(id: "bakery"), isAvailable: false);

            InitSystems(new LoadGameSystem());

            Assert.That(Get<RevenueComponent>(coffee).level, Is.EqualTo(4));
            Assert.That(Get<RevenueComponent>(coffee).isSmallImproved, Is.True);
            Assert.That(Get<RevenueComponent>(coffee).hasManager, Is.True);
            Assert.That(Get<RevenueComponent>(bakery).level, Is.EqualTo(2));
            Assert.That(Get<RevenueComponent>(bakery).isSmallImproved, Is.False);
        }

        [Test]
        public void LoadGameSystem_Init_BusinessMissingFromSave_KeepsSceneValues()
        {
            SaveService.Save(new GameSaveData
            {
                businesses = new[]
                {
                    new BusinessSaveData { id = "coffee", level = 3, isAvailable = true },
                    new BusinessSaveData { id = "removed_business", level = 9, isAvailable = true }
                }
            });
            CreateBank(0f);
            int coffee = CreateBusiness(Objects.CreateBusinessData(id: "coffee"), isAvailable: false);
            int added = CreateBusiness(Objects.CreateBusinessData(id: "new_business"), isAvailable: false, level: 1);

            InitSystems(new LoadGameSystem());

            Assert.That(Get<RevenueComponent>(coffee).level, Is.EqualTo(3));
            Assert.That(Get<RevenueComponent>(added).level, Is.EqualTo(1));
            Assert.That(Get<RevenueComponent>(added).isAvailable, Is.False);
        }

        [Test]
        public void LoadGameSystem_Init_DuplicateIdInSave_KeepsFirstAndWarns()
        {
            SaveService.Save(new GameSaveData
            {
                businesses = new[]
                {
                    new BusinessSaveData { id = "coffee", level = 2 },
                    new BusinessSaveData { id = "coffee", level = 5 }
                }
            });
            CreateBank(0f);
            int coffee = CreateBusiness(Objects.CreateBusinessData(id: "coffee"));
            LogAssert.Expect(LogType.Warning, new Regex("Duplicate business id 'coffee'"));

            InitSystems(new LoadGameSystem());

            Assert.That(Get<RevenueComponent>(coffee).level, Is.EqualTo(2));
        }

        [Test]
        public void LoadGameSystem_Init_LegacySaveWithoutIds_RestoresInFilterOrder()
        {
            SaveService.Save(new GameSaveData
            {
                bankBalance = 123f,
                businesses = new[]
                {
                    new BusinessSaveData { level = 4, isAvailable = true, isHugeImproved = true },
                    new BusinessSaveData { level = 1, isAvailable = false }
                }
            });
            int bank = CreateBank(0f);
            int first = CreateBusiness(Objects.CreateBusinessData(), isAvailable: false);
            int second = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true);

            InitSystems(new LoadGameSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(123f));
            Assert.That(Get<RevenueComponent>(first).level, Is.EqualTo(4));
            Assert.That(Get<RevenueComponent>(first).isAvailable, Is.True);
            Assert.That(Get<RevenueComponent>(first).isHugeImproved, Is.True);
            Assert.That(Get<RevenueComponent>(second).isAvailable, Is.False);
            Assert.That(Has<LastSaveTimeComponent>(bank), Is.True);
            Assert.That(Get<LastSaveTimeComponent>(bank).ticks, Is.GreaterThan(0));
        }

        [Test]
        public void LoadGameSystem_Init_ClampsLevelToValidRange()
        {
            SaveService.Save(new GameSaveData
            {
                businesses = new[]
                {
                    new BusinessSaveData { level = 99 },
                    new BusinessSaveData { level = 0 }
                }
            });
            CreateBank(0f);
            int tooHigh = CreateBusiness(Objects.CreateBusinessData(maxLevel: 10));
            int tooLow = CreateBusiness(Objects.CreateBusinessData(maxLevel: 10));

            InitSystems(new LoadGameSystem());

            Assert.That(Get<RevenueComponent>(tooHigh).level, Is.EqualTo(10));
            Assert.That(Get<RevenueComponent>(tooLow).level, Is.EqualTo(1));
        }

        [Test]
        public void SaveThenLoad_RoundTripsEarningsPrestigeAndDailyReward()
        {
            int bank = CreateBank(10);
            ref BankComponent bankComponent = ref Get<BankComponent>(bank);
            bankComponent.totalEarned = 500;
            bankComponent.earnedSinceReset = 200;
            ref PrestigeComponent prestige = ref AddPrestige(bank, points: 7);
            prestige.resets = 2;
            ref DailyRewardComponent daily = ref World.GetPool<DailyRewardComponent>().Add(bank);
            daily.lastClaimTicks = 123456789;
            daily.streak = 4;
            SaveGameSystem save = new SaveGameSystem();
            InitSystems(save);
            save.SaveProgress();
            Systems.Destroy();
            Systems = null;

            World.Destroy();
            World = new Leopotam.EcsLite.EcsWorld();
            int loadedBank = CreateBank(0);
            AddPrestige(loadedBank);
            World.GetPool<DailyRewardComponent>().Add(loadedBank);
            InitSystems(new LoadGameSystem());

            Assert.That(Get<BankComponent>(loadedBank).totalEarned, Is.EqualTo(500));
            Assert.That(Get<BankComponent>(loadedBank).earnedSinceReset, Is.EqualTo(200));
            Assert.That(Get<PrestigeComponent>(loadedBank).points, Is.EqualTo(7));
            Assert.That(Get<PrestigeComponent>(loadedBank).resets, Is.EqualTo(2));
            Assert.That(Get<DailyRewardComponent>(loadedBank).lastClaimTicks, Is.EqualTo(123456789));
            Assert.That(Get<DailyRewardComponent>(loadedBank).streak, Is.EqualTo(4));
        }

        [Test]
        public void LoadGameSystem_Init_NoSave_KeepsSceneValues()
        {
            int bank = CreateBank(5f);
            int business = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 2);

            InitSystems(new LoadGameSystem());

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(5f));
            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(2));
            Assert.That(Has<LastSaveTimeComponent>(bank), Is.False);
        }
    }
}
