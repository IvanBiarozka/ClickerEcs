using ClickToEarn.Events;
using ClickToEarn.Systems.Input;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class BusinessInputSystemTests : EcsTestBase
    {
        [Test]
        public void ButtonClick_RaisesRequestOnBusinessEntity()
        {
            int business = CreateBusiness(Objects.CreateBusinessData());
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessInputSystem());

            view.LvlUpButton.onClick.Invoke();
            view.UnlockButton.onClick.Invoke();
            view.SmallImprovementButton.onClick.Invoke();
            view.HugeImprovementButton.onClick.Invoke();
            view.HireManagerButton.onClick.Invoke();

            Assert.That(Has<LevelUpBusinessEvent>(business), Is.True);
            Assert.That(Has<HireManagerEvent>(business), Is.True);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.True);
            Assert.That(Has<SmallImproveBusinessEvent>(business), Is.True);
            Assert.That(Has<HugeImproveBusinessEvent>(business), Is.True);
        }

        [Test]
        public void ButtonClick_TwiceInOneFrame_DoesNotThrow()
        {
            int business = CreateBusiness(Objects.CreateBusinessData());
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessInputSystem());

            view.LvlUpButton.onClick.Invoke();

            Assert.DoesNotThrow(() => view.LvlUpButton.onClick.Invoke());
        }

        [Test]
        public void Destroy_RemovesAllButtonListeners()
        {
            int business = CreateBusiness(Objects.CreateBusinessData());
            TestBusinessView view = AttachBusinessView(business);
            InitSystems(new BusinessInputSystem());

            Systems.Destroy();
            Systems = null;
            view.LvlUpButton.onClick.Invoke();
            view.UnlockButton.onClick.Invoke();
            view.SmallImprovementButton.onClick.Invoke();
            view.HugeImprovementButton.onClick.Invoke();

            Assert.That(Has<LevelUpBusinessEvent>(business), Is.False);
            Assert.That(Has<UnlockBusinessEvent>(business), Is.False);
            Assert.That(Has<SmallImproveBusinessEvent>(business), Is.False);
            Assert.That(Has<HugeImproveBusinessEvent>(business), Is.False);
        }
    }
}
