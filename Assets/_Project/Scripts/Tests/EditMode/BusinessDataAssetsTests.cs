using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ClickToEarn.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Save files are keyed by <see cref="BusinessDataContainer.Id"/>: taken from the asset GUID once,
    /// then frozen. Checks the real project assets (on disk) and the OnValidate behaviour.
    /// </summary>
    public class BusinessDataAssetsTests
    {
        private const string TempRoot = "Assets/_BusinessDataAssetsTests_Temp";

        [TearDown]
        public void TearDown()
        {
            if (AssetDatabase.IsValidFolder(TempRoot))
                AssetDatabase.DeleteAsset(TempRoot);
        }

        /// <summary>Reads the id from the asset file itself: loading would run OnValidate and hide a stale value.</summary>
        [Test]
        public void ProjectConfigs_IdsOnDiskAreGuidShapedAndUnique()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(BusinessDataContainer), new[] { "Assets/_Project" });
            Assert.That(guids, Is.Not.Empty, "No BusinessDataContainer assets found.");

            HashSet<string> ids = new HashSet<string>();
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Match match = Regex.Match(File.ReadAllText(path), @"<Id>k__BackingField: ([^\r\n]*)");
                Assert.That(match.Success, Is.True, $"{path} has no Id on disk.");

                string id = match.Groups[1].Value.Trim();
                Assert.That(id, Does.Match("^[0-9a-f]{32}$"), $"Id of {path} on disk is not GUID-shaped: '{id}'.");
                Assert.That(ids.Add(id), Is.True, $"Duplicate Id '{id}' on disk ({path}).");
            }
        }

        [Test]
        public void NewAsset_GetsIdFromGuid()
        {
            string path = CreateTempAsset("New.asset");

            BusinessDataContainer config = Reload(path);

            Assert.That(config.Id, Is.EqualTo(AssetDatabase.AssetPathToGUID(path)));
        }

        [Test]
        public void DuplicatedAsset_GetsItsOwnId()
        {
            string originalPath = CreateTempAsset("Original.asset");
            string copyPath = TempRoot + "/Copy.asset";
            Assert.That(AssetDatabase.CopyAsset(originalPath, copyPath), Is.True);

            BusinessDataContainer original = Reload(originalPath);
            BusinessDataContainer copy = Reload(copyPath);

            Assert.That(copy.Id, Is.EqualTo(AssetDatabase.AssetPathToGUID(copyPath)));
            Assert.That(copy.Id, Is.Not.EqualTo(original.Id));
        }

        [Test]
        public void IdFromLostMeta_IsKeptAndNotResetToNewGuid()
        {
            string path = CreateTempAsset("LostMeta.asset");
            Reload(path);
            const string oldId = "0123456789abcdef0123456789abcdef";
            string yaml = File.ReadAllText(path);
            yaml = Regex.Replace(yaml, @"<Id>k__BackingField:[^\n]*", "<Id>k__BackingField: " + oldId);
            if (!yaml.Contains(oldId))
                yaml = yaml.TrimEnd() + "\n  <Id>k__BackingField: " + oldId + "\n";
            File.WriteAllText(path, yaml);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            BusinessDataContainer config = Reload(path);

            Assert.That(config.Id, Is.EqualTo(oldId));
        }

        [Test]
        public void ManualEdit_IsReverted()
        {
            string path = CreateTempAsset("Edited.asset");
            BusinessDataContainer config = Reload(path);

            SerializedObject so = new SerializedObject(config);
            so.FindProperty("<Id>k__BackingField").stringValue = "hacked";
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(config.Id, Is.EqualTo(AssetDatabase.AssetPathToGUID(path)));
        }

        private static string CreateTempAsset(string fileName)
        {
            if (!AssetDatabase.IsValidFolder(TempRoot))
                AssetDatabase.CreateFolder("Assets", TempRoot.Substring("Assets/".Length));

            string path = TempRoot + "/" + fileName;
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<BusinessDataContainer>(), path);
            AssetDatabase.SaveAssets();
            return path;
        }

        /// <summary>Unloads the in-memory object so the next load deserializes it and runs OnValidate.</summary>
        private static BusinessDataContainer Reload(string path)
        {
            BusinessDataContainer loaded = AssetDatabase.LoadAssetAtPath<BusinessDataContainer>(path);
            Resources.UnloadAsset(loaded);
            return AssetDatabase.LoadAssetAtPath<BusinessDataContainer>(path);
        }
    }
}
