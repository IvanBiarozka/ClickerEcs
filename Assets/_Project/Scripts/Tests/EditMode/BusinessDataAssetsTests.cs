using ClickToEarn.Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Save files are keyed by <see cref="BusinessDataContainer.Id"/>, which must always
    /// equal the asset GUID. Checks the real project assets and the OnValidate behaviour.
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

        [Test]
        public void ProjectConfigs_IdEqualsAssetGuid()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(BusinessDataContainer), new[] { "Assets/_Project" });
            Assert.That(guids, Is.Not.Empty, "No BusinessDataContainer assets found.");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                BusinessDataContainer config = AssetDatabase.LoadAssetAtPath<BusinessDataContainer>(path);

                Assert.That(config.Id, Is.EqualTo(guid), $"Id of {path} does not match its GUID.");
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
