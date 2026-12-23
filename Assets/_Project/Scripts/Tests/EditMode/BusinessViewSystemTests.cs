using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.View;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class BusinessViewSystemTests : EcsTestBase
    {
        [Test]
        public void Run_LockedBusiness_ShowsLockPanel()
        {
            int business = CreateBusiness(Objects.CreateBusinessData(), isAvailable: false);
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessViewSystem());
            AddEvent<BusinessChangedEvent>(business);

            Systems.Run();

            Assert.That(view.LockPanel.activeSelf, Is.True);
            Assert.That(view.UnlockButton.interactable, Is.True);
        }

        [Test]
        public void Run_UnlockedBusiness_RendersState()
        {
            int business = CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 2f, maxLevel: 4), level: 2);
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessViewSystem());
            AddEvent<BusinessChangedEvent>(business);

            Systems.Run();

            Assert.That(view.LockPanel.activeSelf, Is.False);
            Assert.That(view.UnlockButton.interactable, Is.False);
            Assert.That(view.LevelText.text, Is.EqualTo("Level: 2"));
            Assert.That(view.LvlSlider.value, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(view.RevenueText.text, Does.Contain("4.0$/s"));
            Assert.That(view.LvlUpButton.interactable, Is.True);
            Assert.That(view.TitleText.text, Is.EqualTo("Test Business"));
        }

        [Test]
        public void Run_ManagerNotHired_ShowsPriceAndEnablesButtonWhenUnlocked()
        {
            int business = CreateBusiness(Objects.CreateBusinessData(managerPrice: 1500), isAvailable: true);
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessViewSystem());
            AddEvent<BusinessChangedEvent>(business);

            Systems.Run();

            Assert.That(view.ManagerText.text, Does.Contain("1.50K$"));
            Assert.That(view.HireManagerButton.interactable, Is.True);
        }

        [Test]
        public void Run_ManagerHiredOrBusinessLocked_DisablesHireButton()
        {
            int hired = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true);
            Get<RevenueComponent>(hired).hasManager = true;
            int locked = CreateBusiness(Objects.CreateBusinessData(), isAvailable: false);
            TestBusinessView hiredView = AttachBusinessView(hired);
            TestBusinessView lockedView = AttachBusinessView(locked);
            InitSystems(new BusinessViewSystem());
            AddEvent<BusinessChangedEvent>(hired);
            AddEvent<BusinessChangedEvent>(locked);

            Systems.Run();

            Assert.That(hiredView.ManagerText.text, Is.EqualTo("Manager hired"));
            Assert.That(hiredView.HireManagerButton.interactable, Is.False);
            Assert.That(lockedView.HireManagerButton.interactable, Is.False);
        }

        [Test]
        public void Run_BoughtImprovementsAndMaxLevel_DisablesButtons()
        {
            int business = CreateBusiness(Objects.CreateBusinessData(maxLevel: 5), level: 5);
            ref RevenueComponent revenue = ref Get<RevenueComponent>(business);
            revenue.isSmallImproved = true;
            revenue.isHugeImproved = true;
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessViewSystem());
            AddEvent<BusinessChangedEvent>(business);

            Systems.Run();

            Assert.That(view.SmallImprovementButton.interactable, Is.False);
            Assert.That(view.HugeImprovementButton.interactable, Is.False);
            Assert.That(view.LvlUpButton.interactable, Is.False);
        }

        [Test]
        public void Run_WithoutChangedEvent_DoesNotTouchView()
        {
            int business = CreateBusiness(Objects.CreateBusinessData(), level: 3);
            TestBusinessView view = AttachBusinessView(business);
            view.LevelText.text = "untouched";
            InitSystems(new BusinessViewSystem());

            Systems.Run();

            Assert.That(view.LevelText.text, Is.EqualTo("untouched"));
        }
    }
}
