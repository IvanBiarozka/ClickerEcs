using ClickToEarn.Economy;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class EconomyFormulasTests
    {
        [TestCase(1, false, false, 2f)]
        [TestCase(3, false, false, 6f)]
        [TestCase(1, true, false, 3f)]
        [TestCase(1, false, true, 4f)]
        [TestCase(2, true, true, 10f)]
        public void RevenuePerSecond_ScalesByLevelAndAddsBonuses(int level, bool small, bool huge, float expected)
        {
            float revenue = EconomyFormulas.RevenuePerSecond(
                baseRevenue: 2f, level: level,
                smallImprovementPercent: 50f, isSmallImproved: small,
                hugeImprovementPercent: 100f, isHugeImproved: huge);

            Assert.That(revenue, Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void RevenuePerSecond_ImprovementNotBought_PercentIgnored()
        {
            float revenue = EconomyFormulas.RevenuePerSecond(1f, 1, 999f, false, 999f, false);

            Assert.That(revenue, Is.EqualTo(1f));
        }

        [TestCase(1, 20f)]
        [TestCase(4, 50f)]
        public void LevelUpPrice_IsNextLevelTimesPriceToOpen(int level, float expected)
        {
            Assert.That(EconomyFormulas.LevelUpPrice(10f, level), Is.EqualTo(expected).Within(1e-4f));
        }
    }
}
