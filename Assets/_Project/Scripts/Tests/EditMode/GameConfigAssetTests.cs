using System.Collections.Generic;
using ClickToEarn.Data;
using NUnit.Framework;
using UnityEditor;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>Validates the real Data/GameConfig.asset.</summary>
    public class GameConfigAssetTests
    {
        private const string ConfigPath = "Assets/_Project/Data/GameConfig.asset";

        [Test]
        public void Businesses_AreSetUniqueAndAtLeastOneUnlockedAtStart()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            Assert.That(config.Businesses, Is.Not.Empty);
            Assert.That(config.Businesses, Has.None.Null, "Empty slot in GameConfig.Businesses.");
            Assert.That(config.Businesses, Is.Unique, "A business config is listed twice: both cards would share one save id.");
            Assert.That(config.Businesses, Has.Some.Matches<BusinessDataContainer>(b => b.IsUnlockedAtStart),
                "No business is unlocked at start: a new game could never earn money.");
        }

        [Test]
        public void Achievements_HaveUniqueNonEmptyIdsAndTitles()
        {
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            Assert.That(config, Is.Not.Null);
            Assert.That(config.Achievements, Is.Not.Empty);

            HashSet<string> ids = new HashSet<string>();
            foreach (AchievementDefinition achievement in config.Achievements)
            {
                Assert.That(achievement.id, Is.Not.Null.And.Not.Empty);
                Assert.That(achievement.title, Is.Not.Null.And.Not.Empty);
                Assert.That(ids.Add(achievement.id), Is.True, $"Duplicate achievement id '{achievement.id}'.");
            }
        }
    }
}
