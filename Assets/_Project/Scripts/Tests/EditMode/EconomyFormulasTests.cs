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
        public void RevenuePerSecond_ScalesByLevelAndAddsBonuses(int level, bool small, bool huge, double expected)
        {
            double revenue = EconomyFormulas.RevenuePerSecond(
                baseRevenue: 2f, level: level,
                smallImprovementPercent: 50f, isSmallImproved: small,
                hugeImprovementPercent: 100f, isHugeImproved: huge);

            Assert.That(revenue, Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void RevenuePerSecond_ImprovementNotBought_PercentIgnored()
        {
            double revenue = EconomyFormulas.RevenuePerSecond(1f, 1, 999f, false, 999f, false);

            Assert.That(revenue, Is.EqualTo(1f));
        }

        [TestCase(0, 0)]
        [TestCase(999, 0)]
        [TestCase(1000, 1)]
        [TestCase(4000, 2)]
        [TestCase(1e8, 316)]
        public void PrestigePointsFor_IsFloorSqrtOfEarnedOverBase(double earned, long expected)
        {
            Assert.That(EconomyFormulas.PrestigePointsFor(earned, 1000), Is.EqualTo(expected));
        }

        [Test]
        public void PrestigeMultiplier_AddsBonusPerPoint()
        {
            Assert.That(EconomyFormulas.PrestigeMultiplier(3, 10f), Is.EqualTo(1.3).Within(1e-9));
        }

        [TestCase(0, 10.0)]
        [TestCase(1, 11.5)]
        [TestCase(10, 40.455577357)]
        public void LevelUpPrice_IsPriceToOpenTimesGrowthPowLevel(int level, double expected)
        {
            Assert.That(EconomyFormulas.LevelUpPrice(10, 1.15, level), Is.EqualTo(expected).Within(1e-6));
        }
    }
}
