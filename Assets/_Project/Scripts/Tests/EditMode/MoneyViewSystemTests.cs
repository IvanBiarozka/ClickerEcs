using ClickToEarn.Events;
using ClickToEarn.Systems.View;
using ClickToEarn.Views;
using NUnit.Framework;
using TMPro;

namespace ClickToEarn.Tests.EditMode
{
    public class MoneyViewSystemTests : EcsTestBase
    {
        [Test]
        public void Run_BalanceChanged_UpdatesText()
        {
            int bank = CreateBank(12.34f);
            MoneyView view = AttachMoneyView(bank);
            InitSystems(new MoneyViewSystem());
            AddEvent<BalanceChangedEvent>(bank);

            Systems.Run();

            Assert.That(view.GetComponent<TextMeshProUGUI>().text, Is.EqualTo("Money: 12.3$"));
        }

        [Test]
        public void Run_WithoutEvent_DoesNotTouchText()
        {
            int bank = CreateBank(12.34f);
            MoneyView view = AttachMoneyView(bank);
            TextMeshProUGUI text = view.GetComponent<TextMeshProUGUI>();
            text.text = "untouched";
            InitSystems(new MoneyViewSystem());

            Systems.Run();

            Assert.That(text.text, Is.EqualTo("untouched"));
        }
    }
}
