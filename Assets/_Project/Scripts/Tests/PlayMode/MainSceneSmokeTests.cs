using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using ClickToEarn.Infrastructure;
using ClickToEarn.Services.Save;
using ClickToEarn.Views;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace ClickToEarn.Tests.PlayMode
{
    /// <summary>
    /// Boots the real Main scene from a fresh save and drives it through the UI.
    /// The developer's own save file is moved aside for the test and restored after.
    /// Any error logged by the game fails the test (Unity Test Framework default).
    /// </summary>
    public class MainSceneSmokeTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        private const float MaxWaitRealtimeSeconds = 10f;

        private const string BackupSuffix = ".playmode-test-backup";

        private static string PathOf(string fileName) => Path.Combine(Application.persistentDataPath, fileName);

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            // Move the developer's save files (main, temp, backup) aside. A leftover test backup
            // means a previous run crashed: it holds the real file, keep it.
            foreach (string fileName in SaveService.AllFileNames)
            {
                string path = PathOf(fileName);
                if (File.Exists(path) && !File.Exists(path + BackupSuffix))
                {
                    File.Move(path, path + BackupSuffix);
                }
                File.Delete(path);
            }

#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Main scene smoke tests run in the Editor only.");
#endif
            // Let EcsGame.Start (VContainer entry point) build the world and the first Run render the views.
            yield return null;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;

            // Destroying the scope disposes EcsGame, so its final save lands before we restore the real files.
            GameLifetimeScope scope = Object.FindAnyObjectByType<GameLifetimeScope>();
            if (scope != null)
            {
                Object.Destroy(scope.gameObject);
            }
            yield return null;

            foreach (string fileName in SaveService.AllFileNames)
            {
                string path = PathOf(fileName);
                File.Delete(path);
                if (File.Exists(path + BackupSuffix))
                {
                    File.Move(path + BackupSuffix, path);
                }
            }
        }

        [UnityTest]
        public IEnumerator FreshGame_UnlockedBusiness_EarnsMoney()
        {
            double before = ReadMoney();
            Time.timeScale = 10f;

            yield return new WaitForSecondsRealtime(0.5f);

            Assert.That(ReadMoney(), Is.GreaterThan(before));
        }

        [UnityTest]
        public IEnumerator LevelUpButton_WhenAffordable_SpendsMoneyAndSavesNewLevel()
        {
            BusinessView unlocked = Object.FindObjectsByType<BusinessView>(FindObjectsSortMode.None)
                .FirstOrDefault(view => !view.unlockButton.interactable);
            Assert.That(unlocked, Is.Not.Null, "Main scene should start with one unlocked business.");

            // Enough for the first level up of any business in the current balance.
            const double targetMoney = 60;
            Time.timeScale = 100f;
            float deadline = Time.realtimeSinceStartup + MaxWaitRealtimeSeconds;
            while (ReadMoney() < targetMoney && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
            Time.timeScale = 1f;
            Assert.That(ReadMoney(), Is.GreaterThanOrEqualTo(targetMoney), "Did not earn enough money in time.");

            double before = ReadMoney();
            unlocked.lvlUpButton.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.That(ReadMoney(), Is.LessThan(before));
            GameSaveData save = new SaveService().Load();
            Assert.That(save, Is.Not.Null, "Level up should trigger a save.");
            Assert.That(save.businesses.Any(b => b.isAvailable && b.level == 2), Is.True);
            Assert.That(save.businesses.All(b => !string.IsNullOrEmpty(b.id)), Is.True);
        }

        [UnityTest]
        public IEnumerator Panels_AreWiredAndDailyRewardPaysOut()
        {
            Assert.That(Object.FindAnyObjectByType<PrestigeView>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<AchievementsView>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<OfflineIncomeView>().IsShown, Is.False, "Fresh game has no offline income.");
            DailyRewardView daily = Object.FindAnyObjectByType<DailyRewardView>();
            Assert.That(daily.ClaimButton.interactable, Is.True, "Fresh game can claim the daily reward.");

            double before = ReadMoney();
            daily.ClaimButton.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.That(ReadMoney(), Is.GreaterThanOrEqualTo(before + 100));
            Assert.That(daily.ClaimButton.interactable, Is.False);
        }

        [UnityTest]
        public IEnumerator BusinessCards_AreSpawnedFromConfig()
        {
            BusinessView[] cards = Object.FindObjectsByType<BusinessView>(FindObjectsSortMode.InstanceID);
            Assert.That(cards.Length, Is.EqualTo(2));
            Assert.That(cards.Select(card => card.transform.parent.name), Has.All.EqualTo("Content"));
            Assert.That(cards.Count(card => !card.unlockButton.interactable), Is.EqualTo(1),
                "Exactly the business marked unlocked at start is open in a new game.");
            yield break;
        }

        /// <summary>
        /// Not part of the normal run: saves a screenshot of the running game for reviewing UI.
        /// Run with <c>-testFilter MainSceneSmokeTests.CaptureScreenshot</c>; output path from
        /// the CAPTURE_PATH environment variable (default Builds/Captures/Runtime.png).
        /// </summary>
        [UnityTest, Explicit]
        public IEnumerator CaptureScreenshot()
        {
            yield return null;
            RuntimeUiCapture.Capture(System.Environment.GetEnvironmentVariable("CAPTURE_PATH") ?? "Builds/Captures/Runtime.png");
        }

        /// <summary>Parses the money label, e.g. "Money: 23.4$" or "Money: 1.23K$".</summary>
        private static double ReadMoney()
        {
            TextMeshProUGUI text = Object.FindAnyObjectByType<MoneyView>().GetComponent<TextMeshProUGUI>();
            string value = text.text.Substring(text.text.IndexOf(':') + 1).Trim().TrimEnd('$');

            double multiplier = 1;
            int suffix = "KMBT".IndexOf(value[value.Length - 1]);
            if (suffix >= 0)
            {
                multiplier = System.Math.Pow(1000, suffix + 1);
                value = value.Substring(0, value.Length - 1);
            }
            return double.Parse(value, CultureInfo.InvariantCulture) * multiplier;
        }
    }
}
