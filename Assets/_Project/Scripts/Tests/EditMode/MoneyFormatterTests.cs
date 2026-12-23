using ClickToEarn.Economy;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace ClickToEarn.Tests.EditMode
{
    public class MoneyFormatterTests
    {
        [TestCase(0, "0.0")]
        [TestCase(0.3, "0.3")]
        [TestCase(12.34, "12.3")]
        [TestCase(12.39, "12.3")]
        [TestCase(999.99, "999.9")]
        [TestCase(1000, "1.00K")]
        [TestCase(1234.5, "1.23K")]
        [TestCase(12345, "12.3K")]
        [TestCase(123456, "123K")]
        [TestCase(999999, "999K")]
        [TestCase(1e6, "1.00M")]
        [TestCase(1.5e9, "1.50B")]
        [TestCase(2e12, "2.00T")]
        [TestCase(1e15, "1.00aa")]
        [TestCase(4.56e19, "45.6ab")]
        [TestCase(1e93, "1.00ba")]
        [TestCase(-1500, "-1.50K")]
        [TestCase(double.NaN, "NaN")]
        [TestCase(double.PositiveInfinity, "Inf")]
        public void ToString_FormatsWithSuffixes(double value, string expected)
        {
            NUnit.Framework.Assert.That(MoneyFormatter.ToString(value), NUnit.Framework.Is.EqualTo(expected));
        }

        [Test]
        public void ToString_MaxDouble_FitsMaxLength()
        {
            NUnit.Framework.Assert.That(MoneyFormatter.ToString(double.MaxValue).Length,
                NUnit.Framework.Is.LessThanOrEqualTo(MoneyFormatter.MaxLength));
        }

        [Test]
        public void Write_DoesNotAllocate()
        {
            char[] buffer = new char[MoneyFormatter.MaxLength];
            MoneyFormatter.Write(1.5e9, buffer, 0);

            NUnit.Framework.Assert.That(new NUnit.Framework.TestDelegate(() => MoneyFormatter.Write(4.56e19, buffer, 0)),
                Is.Not.AllocatingGCMemory());
        }
    }
}
