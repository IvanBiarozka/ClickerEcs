using System;
using System.IO;
using ClickToEarn.Services.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ClickToEarn.Tests.EditMode
{
    public class SaveServiceTests
    {
        private string _directory;
        private SaveService _service;

        private string FilePath => Path.Combine(_directory, SaveService.FileName);

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "ClickToEarnTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            _service = new SaveService(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void Load_NoFile_ReturnsNull()
        {
            Assert.That(_service.Load(), Is.Null);
        }

        [Test]
        public void SaveThenLoad_RoundTripsData()
        {
            _service.Save(new GameSaveData
            {
                bankBalance = 12.5f,
                businesses = new[] { new BusinessSaveData { level = 3, isAvailable = true, isSmallImproved = true } }
            });

            GameSaveData loaded = _service.Load();

            Assert.That(loaded.bankBalance, Is.EqualTo(12.5f));
            Assert.That(loaded.businesses, Has.Length.EqualTo(1));
            Assert.That(loaded.businesses[0].level, Is.EqualTo(3));
            Assert.That(loaded.businesses[0].isAvailable, Is.True);
            Assert.That(loaded.businesses[0].isSmallImproved, Is.True);
            Assert.That(loaded.businesses[0].isHugeImproved, Is.False);
        }

        [Test]
        public void Save_StampsUtcTime()
        {
            DateTime before = DateTime.UtcNow.AddSeconds(-1);

            _service.Save(new GameSaveData { businesses = Array.Empty<BusinessSaveData>() });

            DateTime saved = DateTime.Parse(_service.Load().lastSaveTimeUtc, null,
                System.Globalization.DateTimeStyles.RoundtripKind);
            Assert.That(saved.ToUniversalTime(), Is.GreaterThanOrEqualTo(before));
        }

        [Test]
        public void Load_CorruptJson_ReturnsNull()
        {
            File.WriteAllText(FilePath, "{ not json");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[SaveService\]"));

            Assert.That(_service.Load(), Is.Null);
        }

        [Test]
        public void Load_JsonWithoutBusinesses_ReturnsNull()
        {
            File.WriteAllText(FilePath, "{ \"bankBalance\": 5 }");

            Assert.That(_service.Load(), Is.Null);
        }
    }
}
