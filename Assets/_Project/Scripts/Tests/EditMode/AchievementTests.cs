using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Services.Save;
using ClickToEarn.Systems.Gameplay;
using ClickToEarn.Systems.Persistence;
using ClickToEarn.Systems.View;
using NUnit.Framework;
using TMPro;

namespace ClickToEarn.Tests.EditMode
{
    public class AchievementTests : EcsTestBase
    {
        private int CreateAchievement(int definitionIndex, bool isCompleted = false)
        {
            int entity = World.NewEntity();
            ref AchievementComponent achievement = ref World.GetPool<AchievementComponent>().Add(entity);
            achievement.definitionIndex = definitionIndex;
            achievement.isCompleted = isCompleted;
            return entity;
        }

        [Test]
        public void InitAchievementsSystem_CreatesEntityPerDefinition()
        {
            TestObjects.SetAchievements(Config,
                TestObjects.Achievement("a", AchievementType.TotalEarned, 1),
                TestObjects.Achievement("b", AchievementType.TotalEarned, 2));

            InitSystems(new InitAchievementsSystem());

            Assert.That(World.Filter<AchievementComponent>().End().GetEntitiesCount(), Is.EqualTo(2));
        }

        [TestCase(AchievementType.TotalEarned, 1000, true)]
        [TestCase(AchievementType.TotalEarned, 1001, false)]
        [TestCase(AchievementType.BusinessesUnlocked, 2, true)]
        [TestCase(AchievementType.BusinessesUnlocked, 3, false)]
        [TestCase(AchievementType.BusinessLevel, 7, true)]
        [TestCase(AchievementType.BusinessLevel, 8, false)]
        [TestCase(AchievementType.ManagersHired, 1, true)]
        [TestCase(AchievementType.ManagersHired, 2, false)]
        [TestCase(AchievementType.PrestigeResets, 2, true)]
        [TestCase(AchievementType.PrestigeResets, 3, false)]
        public void AchievementSystem_CompletesWhenTargetReached(AchievementType type, double target, bool expected)
        {
            TestObjects.SetAchievements(Config, TestObjects.Achievement("test", type, target));
            int bank = CreateBank(0);
            Get<BankComponent>(bank).totalEarned = 1000;
            AddPrestige(bank).resets = 2;
            int managed = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 7);
            Get<RevenueComponent>(managed).hasManager = true;
            CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 2);
            CreateBusiness(Objects.CreateBusinessData(), isAvailable: false, level: 9);
            int achievement = CreateAchievement(0);
            InitSystems(new AchievementSystem());

            Systems.Run();

            Assert.That(Get<AchievementComponent>(achievement).isCompleted, Is.EqualTo(expected));
            Assert.That(Has<AchievementUnlockedEvent>(achievement), Is.EqualTo(expected));
            Assert.That(Has<SaveGameEvent>(achievement), Is.EqualTo(expected));
        }

        [Test]
        public void AchievementSystem_AlreadyCompleted_DoesNotFireAgain()
        {
            TestObjects.SetAchievements(Config, TestObjects.Achievement("test", AchievementType.TotalEarned, 0));
            CreateBank(0);
            int achievement = CreateAchievement(0, isCompleted: true);
            InitSystems(new AchievementSystem());

            Systems.Run();

            Assert.That(Has<AchievementUnlockedEvent>(achievement), Is.False);
        }

        [Test]
        public void SaveThenLoad_RoundTripsCompletedAchievementsById()
        {
            TestObjects.SetAchievements(Config,
                TestObjects.Achievement("first", AchievementType.TotalEarned, 1),
                TestObjects.Achievement("second", AchievementType.TotalEarned, 2));
            CreateBank(0);
            CreateAchievement(0, isCompleted: false);
            CreateAchievement(1, isCompleted: true);
            SaveGameSystem save = new SaveGameSystem();
            InitSystems(save);
            save.SaveProgress();

            GameSaveData data = SaveService.Load();
            Assert.That(data.completedAchievements, Is.EqualTo(new[] { "second" }));

            Systems.Destroy();
            Systems = null;
            World.Destroy();
            World = new Leopotam.EcsLite.EcsWorld();
            CreateBank(0);
            int first = CreateAchievement(0);
            int second = CreateAchievement(1);
            InitSystems(new LoadGameSystem());

            Assert.That(Get<AchievementComponent>(first).isCompleted, Is.False);
            Assert.That(Get<AchievementComponent>(second).isCompleted, Is.True);
        }

        [Test]
        public void AchievementsViewSystem_RendersCountAndList()
        {
            TestObjects.SetAchievements(Config,
                TestObjects.Achievement("Earn a lot", AchievementType.TotalEarned, 1),
                TestObjects.Achievement("Open all", AchievementType.BusinessesUnlocked, 2));
            CreateAchievement(0, isCompleted: true);
            CreateAchievement(1);
            World.GetPool<AchievementsViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateAchievementsView(out TextMeshProUGUI listText);
            InitSystems(new AchievementsViewSystem());

            Systems.Run();

            Assert.That(listText.text, Does.Contain("Achievements 1/2"));
            Assert.That(listText.text, Does.Contain("[x] Earn a lot"));
            Assert.That(listText.text, Does.Contain("[ ] Open all"));
        }

        [Test]
        public void AchievementsViewSystem_RendersOnlyWhenSomethingChanged()
        {
            TestObjects.SetAchievements(Config, TestObjects.Achievement("a", AchievementType.TotalEarned, 1));
            CreateAchievement(0);
            World.GetPool<AchievementsViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateAchievementsView(out TextMeshProUGUI listText);
            InitSystems(new AchievementsViewSystem());
            Systems.Run();
            listText.text = "untouched";

            Systems.Run();

            Assert.That(listText.text, Is.EqualTo("untouched"));
        }
    }
}
