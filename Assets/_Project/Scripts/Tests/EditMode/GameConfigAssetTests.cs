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
