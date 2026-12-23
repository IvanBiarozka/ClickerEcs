using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// Reads and writes <see cref="GameSaveData"/> as JSON (<see cref="JsonUtility"/>). Created by the
    /// composition root (<see cref="Infrastructure.GameLifetimeScope"/>) and injected into the save/load systems.
    ///
    /// Writing never leaves a half-written main file: the new state goes to <see cref="TempFileName"/>,
    /// the current file is copied to <see cref="BackupFileName"/>, then the temp file replaces the main
    /// one (copy/delete/move rather than File.Replace, which WebGL's file system may not support).
    /// Loading tries main → temp (left only by a crash between delete and move) → backup, skipping
    /// files that are missing or unreadable, and migrates old formats (<see cref="SaveMigrations"/>).
    /// </summary>
    public class SaveService
    {
        public const string FileName = "save.json";
        public const string TempFileName = FileName + ".tmp";
        public const string BackupFileName = FileName + ".bak";

        /// <summary>Every file the service may create, for tools and tests that clean up.</summary>
        public static readonly IReadOnlyList<string> AllFileNames = new[] { FileName, TempFileName, BackupFileName };

        private readonly string _filePath;
        private readonly string _tempPath;
        private readonly string _backupPath;

        /// <param name="directory">Directory the save files live in.
        /// Defaults to <see cref="Application.persistentDataPath"/> when null/empty.</param>
        public SaveService(string directory = null)
        {
            string dir = string.IsNullOrEmpty(directory) ? Application.persistentDataPath : directory;
            _filePath = Path.Combine(dir, FileName);
            _tempPath = Path.Combine(dir, TempFileName);
            _backupPath = Path.Combine(dir, BackupFileName);
        }

        /// <summary>
        /// Loads the newest readable save, migrated to <see cref="SaveMigrations.CurrentVersion"/>,
        /// or null if there is none.
        /// </summary>
        public GameSaveData Load()
        {
            foreach (string path in new[] { _filePath, _tempPath, _backupPath })
            {
                GameSaveData data = TryRead(path);
                if (data == null)
                    continue;

                if (path != _filePath)
                {
                    Debug.LogWarning($"[SaveService] Main save missing or unreadable, loaded {Path.GetFileName(path)}.");
                }
                return SaveMigrations.Migrate(data);
            }
            return null;
        }

        /// <summary>Stamps version and time, then writes the state safely (see class summary).</summary>
        public void Save(GameSaveData data)
        {
            try
            {
                data.version = SaveMigrations.CurrentVersion;
                data.lastSaveTimeUtc = DateTime.UtcNow.ToString("o");
                File.WriteAllText(_tempPath, JsonUtility.ToJson(data, prettyPrint: true));

                if (File.Exists(_filePath))
                {
                    File.Copy(_filePath, _backupPath, overwrite: true);
                    File.Delete(_filePath);
                }
                File.Move(_tempPath, _filePath);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] Failed to write save file. {e}");
            }
        }

        private static GameSaveData TryRead(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
                return data?.businesses == null ? null : data;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] Failed to read {Path.GetFileName(path)}. {e.Message}");
                return null;
            }
        }
    }
}
