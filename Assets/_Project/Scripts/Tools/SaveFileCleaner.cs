#if UNITY_EDITOR
using System.IO;
using ClickToEarn.Services.Save;
using UnityEditor;
using UnityEngine;

namespace ClickToEarn.Tools
{
    public static class SaveFileCleaner
    {
        private static string FilePath => Path.Combine(
            Application.persistentDataPath, SaveService.FileName);

        [MenuItem("Tools/Save/Clear Save File")]
        public static void ClearSaveFile()
        {
            string path = FilePath;

            if (!File.Exists(path))
            {
                EditorUtility.DisplayDialog(
                    "Save File Cleaner",
                    $"No save file found.\n\n{path}",
                    "OK");
                return;
            }

            bool confirmed = EditorUtility.DisplayDialog(
                "Save File Cleaner",
                $"Delete save file?\n\n{path}",
                "Delete", "Cancel");

            if (!confirmed)
            {
                return;
            }

            File.Delete(path);
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "Save File Cleaner",
                "Save file deleted.",
                "OK");
        }
    }
}
#endif
