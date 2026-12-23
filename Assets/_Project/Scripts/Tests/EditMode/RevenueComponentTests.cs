using ClickToEarn.Components;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class RevenueComponentTests
    {
        private TestObjects _objects;

        [SetUp]
        public void SetUp() => _objects = new TestObjects();

        [TearDown]
        public void TearDown() => _objects.DestroyAll();

        [Test]
        public void TotalRevenuePerSecond_NoImprovements_EqualsLevelTimesBase()
        {
            RevenueComponent revenue = CreateRevenue(level: 3);

            Assert.That(revenue.TotalRevenuePerSecond, Is.EqualTo(3f * 2f).Within(1e-4f));
        }

        [Test]
        public void TotalRevenuePerSecond_SmallImproved_AddsSmallPercent()
        {
            RevenueComponent revenue = CreateRevenue(level: 1);
            revenue.isSmallImproved = true;

            Assert.That(revenue.TotalRevenuePerSecond, Is.EqualTo(2f * 1.5f).Within(1e-4f));
        }

        [Test]
        public void TotalRevenuePerSecond_BothImproved_AddsBothPercents()
        {
            RevenueComponent revenue = CreateRevenue(level: 2);
            revenue.isSmallImproved = true;
            revenue.isHugeImproved = true;

            Assert.That(revenue.TotalRevenuePerSecond, Is.EqualTo(2f * 2f * (1f + 0.5f + 1f)).Within(1e-4f));
        }

        [Test]
        public void LevelUpPrice_IsNextLevelTimesPriceToOpen()
        {
            RevenueComponent revenue = CreateRevenue(level: 4);

            Assert.That(revenue.LevelUpPrice, Is.EqualTo(5f * 10f).Within(1e-4f));
        }

        private RevenueComponent CreateRevenue(int level) => new RevenueComponent
        {
            businessDataContainer = _objects.CreateBusinessData(
                revenuePerSecond: 2f, priceToOpen: 10f, smallImprovementPercent: 50f, hugeImprovementPercent: 100f),
            level = level
        };
    }
}
