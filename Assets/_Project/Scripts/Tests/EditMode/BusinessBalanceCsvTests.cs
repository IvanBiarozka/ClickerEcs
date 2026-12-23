using System;
using System.Collections.Generic;
using ClickToEarn.Balance;
using ClickToEarn.Data;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class BusinessBalanceCsvTests
    {
        private const string Header =
            "asset,displayName,unlockedAtStart,revenuePerSecond,maxLevel,priceToOpen,priceGrowth,smallImprovementPrice," +
            "hugeImprovementPrice,smallImprovementPercent,hugeImprovementPercent,managerPrice\n";

        [Test]
        public void Parse_ReadsRowsWithInvariantNumbers()
        {
            List<BusinessBalanceRow> rows = BusinessBalanceCsv.Parse(
                Header + "BusinessData1,Lemonade Stand,TRUE,1.5,25,10,1.15,20,50,50,100,50\n");

            Assert.That(rows, Has.Count.EqualTo(1));
            BusinessBalanceRow row = rows[0];
            Assert.That(row.Asset, Is.EqualTo("BusinessData1"));
            Assert.That(row.DisplayName, Is.EqualTo("Lemonade Stand"));
            Assert.That(row.UnlockedAtStart, Is.True);
            Assert.That(row.RevenuePerSecond, Is.EqualTo(1.5));
            Assert.That(row.MaxLevel, Is.EqualTo(25));
            Assert.That(row.PriceGrowth, Is.EqualTo(1.15));
            Assert.That(row.HugeImprovementPercent, Is.EqualTo(100f));
            Assert.That(row.ManagerPrice, Is.EqualTo(50));
        }

        [Test]
        public void Parse_QuotedFieldsAndBlankLinesAndColumnOrder()
        {
            string csv = "displayName,asset,unlockedAtStart,revenuePerSecond,maxLevel,priceToOpen,priceGrowth,smallImprovementPrice," +
                "hugeImprovementPrice,smallImprovementPercent,hugeImprovementPercent,managerPrice\r\n" +
                "\"Bob's \"\"Best\"\", Inc.\",BusinessData3,0,2,10,30,1.2,1,2,3,4,5\r\n\r\n";

            BusinessBalanceRow row = BusinessBalanceCsv.Parse(csv)[0];

            Assert.That(row.DisplayName, Is.EqualTo("Bob's \"Best\", Inc."));
            Assert.That(row.Asset, Is.EqualTo("BusinessData3"));
        }

        [Test]
        public void Parse_MissingColumn_Throws()
        {
            Assert.Throws<FormatException>(() => BusinessBalanceCsv.Parse("asset,displayName\nA,B\n"));
        }

        [Test]
        public void Parse_BadNumber_ThrowsWithLine()
        {
            FormatException error = Assert.Throws<FormatException>(() =>
                BusinessBalanceCsv.Parse(Header + "A,B,false,abc,1,1,1,1,1,1,1\n"));
            Assert.That(error.Message, Does.Contain("Line 2"));
        }

        [Test]
        public void Parse_BadFlag_Throws()
        {
            Assert.Throws<FormatException>(() => BusinessBalanceCsv.Parse(Header + "A,B,maybe,1,1,1,1,1,1,1,1,1\n"));
        }

        [Test]
        public void WriteThenParse_RoundTrips()
        {
            BusinessBalanceRow original = new BusinessBalanceRow
            {
                Asset = "X", DisplayName = "Comma, Name", UnlockedAtStart = true, RevenuePerSecond = 0.1, MaxLevel = 3, PriceToOpen = 1e12,
                PriceGrowth = 1.07, SmallImprovementPrice = 2, HugeImprovementPrice = 3,
                SmallImprovementPercent = 25.5f, HugeImprovementPercent = 75f, ManagerPrice = 4
            };

            BusinessBalanceRow parsed = BusinessBalanceCsv.Parse(BusinessBalanceCsv.Write(new[] { original }))[0];

            Assert.That(parsed.DisplayName, Is.EqualTo(original.DisplayName));
            Assert.That(parsed.UnlockedAtStart, Is.True);
            Assert.That(parsed.RevenuePerSecond, Is.EqualTo(original.RevenuePerSecond));
            Assert.That(parsed.PriceToOpen, Is.EqualTo(original.PriceToOpen));
            Assert.That(parsed.PriceGrowth, Is.EqualTo(original.PriceGrowth));
            Assert.That(parsed.SmallImprovementPercent, Is.EqualTo(original.SmallImprovementPercent));
        }

        [Test]
        public void Apply_WritesRowIntoConfig()
        {
            TestObjects objects = new TestObjects();
            try
            {
                BusinessDataContainer config = objects.CreateBusinessData();
                BusinessBalanceRow row = BalanceTools.ToRow(config);
                row.DisplayName = "Renamed";
                row.PriceGrowth = 1.3;
                row.MaxLevel = 42;

                BalanceTools.Apply(row, config);

                Assert.That(config.DisplayName, Is.EqualTo("Renamed"));
                Assert.That(config.PriceGrowth, Is.EqualTo(1.3));
                Assert.That(config.MaxLevel, Is.EqualTo(42));
            }
            finally
            {
                objects.DestroyAll();
            }
        }
    }
}
