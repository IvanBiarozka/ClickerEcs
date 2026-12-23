using ClickToEarn.Events;
using ClickToEarn.Systems.View;
using ClickToEarn.Views;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class OfflineIncomeViewSystemTests : EcsTestBase
    {
        [Test]
        public void Run_OfflineIncomeEarned_ShowsPopupWithAmountAndDuration()
        {
            int bank = CreateBank(0);
            TestOfflineIncomeView view = AttachOfflineIncomeView();
            ref OfflineIncomeEarnedEvent earned = ref World.GetPool<OfflineIncomeEarnedEvent>().Add(bank);
            earned.amount = 7200;
            earned.seconds = 3600 + 5 * 60;
            InitSystems(new OfflineIncomeViewSystem());

            Systems.Run();

            Assert.That(view.Window.activeSelf, Is.True);
            Assert.That(view.MessageText.text, Does.Contain("7.20K$"));
            Assert.That(view.MessageText.text, Does.Contain("1h 5m"));
        }

        [Test]
        public void Run_NoEvent_PopupStaysHidden()
        {
            CreateBank(0);
            TestOfflineIncomeView view = AttachOfflineIncomeView();
            InitSystems(new OfflineIncomeViewSystem());

            Systems.Run();

            Assert.That(view.Window.activeSelf, Is.False);
        }

        [Test]
        public void Hide_ClosesPopup()
        {
            TestOfflineIncomeView view = Objects.CreateOfflineIncomeView();
            view.View.Show(1, 120);

            view.View.Hide();

            Assert.That(view.View.IsShown, Is.False);
        }

        [TestCase(45, "45s")]
        [TestCase(125, "2m 5s")]
        [TestCase(3 * 3600 + 7 * 60, "3h 7m")]
        public void FormatDuration_PicksLargestUnits(double seconds, string expected)
        {
            Assert.That(OfflineIncomeView.FormatDuration(seconds), Is.EqualTo(expected));
        }
    }
}
