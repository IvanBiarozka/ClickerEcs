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
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"\[SaveService\] Failed to read"));

            Assert.That(_service.Load(), Is.Null);
        }

        private string PathOf(string fileName) => Path.Combine(_directory, fileName);

        private static GameSaveData SaveWithBalance(double balance) =>
            new GameSaveData { bankBalance = balance, businesses = Array.Empty<BusinessSaveData>() };

        [Test]
        public void Save_ReplacesMainKeepsPreviousAsBackupAndLeavesNoTemp()
        {
            _service.Save(SaveWithBalance(1));
            _service.Save(SaveWithBalance(2));

            Assert.That(_service.Load().bankBalance, Is.EqualTo(2));
            Assert.That(File.Exists(PathOf(SaveService.TempFileName)), Is.False);
            Assert.That(JsonUtility.FromJson<GameSaveData>(File.ReadAllText(PathOf(SaveService.BackupFileName))).bankBalance,
                Is.EqualTo(1));
        }

        [Test]
        public void Load_CorruptMain_FallsBackToBackup()
        {
            _service.Save(SaveWithBalance(1));
            _service.Save(SaveWithBalance(2));
            File.WriteAllText(FilePath, "{ broken");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"Failed to read save\.json"));
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"loaded save\.json\.bak"));

            Assert.That(_service.Load().bankBalance, Is.EqualTo(1));
        }

        [Test]
        public void Load_CrashBetweenDeleteAndMove_LoadsTempFile()
        {
            File.WriteAllText(PathOf(SaveService.TempFileName), JsonUtility.ToJson(SaveWithBalance(5)));
            File.WriteAllText(PathOf(SaveService.BackupFileName), JsonUtility.ToJson(SaveWithBalance(4)));
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"loaded save\.json\.tmp"));

            Assert.That(_service.Load().bankBalance, Is.EqualTo(5));
        }

        [Test]
        public void Save_StampsCurrentVersion()
        {
            _service.Save(SaveWithBalance(0));

            Assert.That(_service.Load().version, Is.EqualTo(SaveMigrations.CurrentVersion));
        }

        [Test]
        public void Load_UnversionedSave_IsMigratedToCurrentVersion()
        {
            File.WriteAllText(FilePath, "{ \"bankBalance\": 3, \"businesses\": [ { \"level\": 2 } ] }");

            GameSaveData loaded = _service.Load();

            Assert.That(loaded.version, Is.EqualTo(SaveMigrations.CurrentVersion));
            Assert.That(loaded.completedAchievements, Is.Not.Null);
            Assert.That(loaded.businesses[0].id, Is.Not.Null);
            Assert.That(loaded.businesses[0].level, Is.EqualTo(2));
        }

        [Test]
        public void Load_NewerVersion_LoadsWithWarning()
        {
            File.WriteAllText(FilePath, $"{{ \"version\": {SaveMigrations.CurrentVersion + 1}, \"bankBalance\": 7, \"businesses\": [] }}");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(@"newer than"));

            Assert.That(_service.Load().bankBalance, Is.EqualTo(7));
        }

        [Test]
        public void Load_JsonWithoutBusinesses_ReturnsNull()
        {
            File.WriteAllText(FilePath, "{ \"bankBalance\": 5 }");

            Assert.That(_service.Load(), Is.Null);
        }
    }
}
