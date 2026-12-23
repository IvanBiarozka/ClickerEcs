using System;
using System.IO;
using UnityEngine;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// File-I/O wrapper that serialize/deserialize game state with Unity's
    /// built-in <see cref="JsonUtility"/>. Created once by the composition root
    /// (<see cref="Infrastructure.GameLifetimeScope"/>) and injected into the load/save systems
    /// </summary>
    public class SaveService
    {
        public const string FileName = "save.json";
        private readonly string _filePath;

        /// <param name="directory">Directory the save file lives in.
        /// Defaults to <see cref="Application.persistentDataPath"/> when null/empty.</param>
        public SaveService(string directory = null)
        {
            string dir = string.IsNullOrEmpty(directory) ? Application.persistentDataPath : directory;
            _filePath = Path.Combine(dir, FileName);
        }

        /// <summary>
        /// Loads the saved game, or null if no save exists or it cannot be read.
        /// </summary>
        public GameSaveData Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return null;
                
                string json = File.ReadAllText(_filePath);
                GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

                if (data == null || data.businesses == null)
                    return null;
                
                return data;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] Failed to load save file, starting fresh. {e}");
                return null;
            }
        }

        /// <summary>
        /// Writes the given state to disk.
        /// </summary>
        public void Save(GameSaveData data)
        {
            try
            {
                data.lastSaveTimeUtc = DateTime.UtcNow.ToString("o");
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] Failed to write save file. {e}");
            }
        }
    }
}
