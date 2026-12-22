using System.IO;
using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Services.Save;
using ClickToEarn.Systems;
using NUnit.Framework;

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
            int first = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 3);
            CreateBusiness(Objects.CreateBusinessData(), isAvailable: false, level: 1);
            Get<RevenueComponent>(first).isSmallImproved = true;
            InitSystems(new SaveGameSystem());
            AddEvent<SaveGameEvent>(first);

            Systems.Run();

            GameSaveData save = SaveService.Load();
            Assert.That(save, Is.Not.Null);
            Assert.That(save.bankBalance, Is.EqualTo(55f));
            Assert.That(save.businesses.Length, Is.EqualTo(2));
            Assert.That(save.businesses[0].level, Is.EqualTo(3));
            Assert.That(save.businesses[0].isAvailable, Is.True);
            Assert.That(save.businesses[0].isSmallImproved, Is.True);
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
        public void LoadGameSystem_Init_RestoresStateInFilterOrder()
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
