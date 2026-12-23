using System.IO;
using System.Linq;
using ClickToEarn.Services.Save;
using UnityEditor;
using UnityEngine;

namespace ClickToEarn.Tools
{
    public static class SaveFileCleaner
    {
        [MenuItem("Tools/Save/Clear Save File")]
        public static void ClearSaveFile()
        {
            string[] existing = SaveService.AllFileNames
                .Select(name => Path.Combine(Application.persistentDataPath, name))
                .Where(File.Exists)
                .ToArray();

            if (existing.Length == 0)
            {
                EditorUtility.DisplayDialog(
                    "Save File Cleaner",
                    $"No save files found.\n\n{Application.persistentDataPath}",
                    "OK");
                return;
            }

            bool confirmed = EditorUtility.DisplayDialog(
                "Save File Cleaner",
                $"Delete save files (including backup)?\n\n{string.Join("\n", existing)}",
                "Delete", "Cancel");

            if (!confirmed)
            {
                return;
            }

            foreach (string path in existing)
            {
                File.Delete(path);
            }
            EditorUtility.DisplayDialog(
                "Save File Cleaner",
                "Save files deleted.",
                "OK");
        }
    }
}
