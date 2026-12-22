using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class InitBusinessSystemTests : EcsTestBase
    {
        [Test]
        public void Init_RestoredImprovements_DisablesTheirButtons()
        {
            TestBusinessView view = Objects.CreateBusinessView();
            int business = CreateBusiness(Objects.CreateBusinessData(), view: view);
            ref RevenueComponent revenue = ref Get<RevenueComponent>(business);
            revenue.isSmallImproved = true;
            revenue.isHugeImproved = true;

            InitSystems(new InitBusinessSystem());

            Assert.That(view.SmallImprovementButton.interactable, Is.False);
            Assert.That(view.HugeImprovementButton.interactable, Is.False);
        }

        [Test]
        public void Init_MaxLevel_DisablesLevelUpButton()
        {
            TestBusinessView view = Objects.CreateBusinessView();
            CreateBusiness(Objects.CreateBusinessData(maxLevel: 5), level: 5, view: view);

            InitSystems(new InitBusinessSystem());

            Assert.That(view.LvlUpButton.interactable, Is.False);
        }

        [Test]
        public void ButtonClick_RaisesEventOnBusinessEntity()
        {
            TestBusinessView view = Objects.CreateBusinessView();
            int business = CreateBusiness(Objects.CreateBusinessData(), view: view);
            InitSystems(new InitBusinessSystem());

            view.LvlUpButton.onClick.Invoke();
            view.UnlockButton.onClick.Invoke();
            view.SmallImprovementButton.onClick.Invoke();
            view.HugeImprovementButton.onClick.Invoke();

            Assert.That(Has<LevelUpBusinessEvent>(business), Is.True);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.True);
            Assert.That(Has<SmallImproveBusinessEvent>(business), Is.True);
            Assert.That(Has<HugeImproveBusinessEvent>(business), Is.True);
        }

        [Test]
        public void ButtonClick_TwiceInOneFrame_DoesNotThrow()
        {
            TestBusinessView view = Objects.CreateBusinessView();
            CreateBusiness(Objects.CreateBusinessData(), view: view);
            InitSystems(new InitBusinessSystem());

            view.LvlUpButton.onClick.Invoke();

            Assert.DoesNotThrow(() => view.LvlUpButton.onClick.Invoke());
        }

        [Test]
        public void Destroy_RemovesAllButtonListeners()
        {
            TestBusinessView view = Objects.CreateBusinessView();
            int business = CreateBusiness(Objects.CreateBusinessData(), view: view);
            InitSystems(new InitBusinessSystem());

            Systems.Destroy();
            Systems = null;
            view.LvlUpButton.onClick.Invoke();
            view.UnlockButton.onClick.Invoke();

            Assert.That(Has<LevelUpBusinessEvent>(business), Is.False);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.False);
        }
    }
}
