using ClickToEarn.Views;
using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace ClickToEarn.Tests.EditMode
{
    public class CachedTextTests
    {
        private GameObject _go;
        private TextMeshProUGUI _tmp;
        private CachedText _text;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("CachedText", typeof(RectTransform));
            _tmp = _go.AddComponent<TextMeshProUGUI>();
            _text = new CachedText(_tmp, capacity: 4);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_go);

        [Test]
        public void Commit_WritesBuiltText()
        {
            _text.Begin().Append("Level: ").AppendInt(-42).Append(' ').AppendMoney(1234.5).Append('$').Commit();

            Assert.That(_tmp.text, Is.EqualTo("Level: -42 1.23K$"));
        }

        [Test]
        public void Commit_SameText_DoesNotRewrite()
        {
            _text.Begin().Append("A").AppendInt(1).Commit();
            _tmp.text = "untouched";

            bool changed = _text.Begin().Append("A").AppendInt(1).Commit();

            Assert.That(changed, Is.False);
            Assert.That(_tmp.text, Is.EqualTo("untouched"));
        }

        [TestCase(30, "30")]
        [TestCase(2.5, "2.5")]
        [TestCase(0, "0")]
        public void AppendCompact_DropsZeroDecimal(double value, string expected)
        {
            _text.Begin().AppendCompact(value).Commit();

            Assert.That(_tmp.text, Is.EqualTo(expected));
        }
    }
}
