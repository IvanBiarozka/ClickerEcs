using ClickToEarn.Views;
using NUnit.Framework;
using TMPro;

namespace ClickToEarn.Tests.EditMode
{
    public class MoneyViewTests
    {
        private TestObjects _objects;
        private MoneyView _view;
        private TextMeshProUGUI _text;

        [SetUp]
        public void SetUp()
        {
            _objects = new TestObjects();
            _view = _objects.CreateMoneyView();
            _text = _view.GetComponent<TextMeshProUGUI>();
        }

        [TearDown]
        public void TearDown() => _objects.DestroyAll();

        [Test]
        public void UpdateMoneyText_FormatsWithOneDecimal()
        {
            _view.UpdateMoneyText(12.34f);

            Assert.That(_text.text, Is.EqualTo("Money: 12.3$"));
        }

        [Test]
        public void UpdateMoneyText_SameDisplayedValue_DoesNotRewriteText()
        {
            _view.UpdateMoneyText(12.31f);
            _text.text = "sentinel";

            _view.UpdateMoneyText(12.38f);

            Assert.That(_text.text, Is.EqualTo("sentinel"));
        }

        [Test]
        public void UpdateMoneyText_DisplayedValueChanged_UpdatesText()
        {
            _view.UpdateMoneyText(12.31f);

            _view.UpdateMoneyText(12.41f);

            Assert.That(_text.text, Is.EqualTo("Money: 12.4$"));
        }
    }
}
