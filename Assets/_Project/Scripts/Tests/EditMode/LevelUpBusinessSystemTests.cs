using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class LevelUpBusinessSystemTests : EcsTestBase
    {
        [Test]
        public void Run_EnoughMoney_LevelIncreasedAndCharged()
        {
            int bank = CreateBank(100f);
            TestBusinessView view = Objects.CreateBusinessView();
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 10f), level: 1, view: view);
            InitSystems(new LevelUpBusinessSystem());
            AddEvent<LevelUpBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(2));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(80f).Within(1e-4f));
            Assert.That(view.LevelText.text, Is.EqualTo("Level: 2"));
            Assert.That(Has<SaveGameEvent>(business), Is.True);
            Assert.That(Has<LevelUpBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_NotEnoughMoney_LevelUnchanged()
        {
            int bank = CreateBank(5f);
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 10f), level: 1);
            InitSystems(new LevelUpBusinessSystem());
            AddEvent<LevelUpBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(1));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(5f));
            Assert.That(Has<LevelUpBusinessEvent>(business), Is.False);
        }

        [Test]
        public void Run_Locked_LevelUnchanged()
        {
            int bank = CreateBank(100f);
            int business = CreateBusiness(Objects.CreateBusinessData(priceToOpen: 10f), isAvailable: false);
            InitSystems(new LevelUpBusinessSystem());
            AddEvent<LevelUpBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(1));
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(100f));
        }

        [Test]
        public void Run_ReachesMaxLevel_DisablesLevelUpButton()
        {
            CreateBank(1000f);
            TestBusinessView view = Objects.CreateBusinessView();
            int business = CreateBusiness(Objects.CreateBusinessData(maxLevel: 3, priceToOpen: 10f), level: 2, view: view);
            InitSystems(new LevelUpBusinessSystem());
            AddEvent<LevelUpBusinessEvent>(business);

            Systems.Run();

            Assert.That(Get<RevenueComponent>(business).level, Is.EqualTo(3));
            Assert.That(view.LvlUpButton.interactable, Is.False);
        }
    }
}
