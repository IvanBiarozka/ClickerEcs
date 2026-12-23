using UnityEngine;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// Brings old saves up to <see cref="CurrentVersion"/>. Each step upgrades one version in place.
    ///
    /// To change the save format: bump <see cref="CurrentVersion"/>, add a step for the old version
    /// below, and a test with a save of the old shape. New fields with a sensible default need no step
    /// (JsonUtility leaves missing fields at their initializer). Renamed or restructured fields do:
    /// keep the old field in <see cref="GameSaveData"/> marked obsolete, move its value in the step.
    /// </summary>
    public static class SaveMigrations
    {
        /// <summary>
        /// 0 — saves written before versioning (format grew additively; business ids may be missing,
        /// then <see cref="Systems.Persistence.LoadGameSystem"/> matches by order).
        /// 1 — versioned saves.
        /// </summary>
        public const int CurrentVersion = 1;

        public static GameSaveData Migrate(GameSaveData data)
        {
            if (data.version > CurrentVersion)
            {
                Debug.LogWarning($"[SaveMigrations] Save version {data.version} is newer than {CurrentVersion}; " +
                    "loading what this version understands.");
                return data;
            }

            if (data.version < 1)
            {
                FromV0(data);
                data.version = 1;
            }

            return data;
        }

        /// <summary>v0 → v1: arrays added over time may be absent in old files.</summary>
        private static void FromV0(GameSaveData data)
        {
            data.completedAchievements ??= new string[0];
            foreach (BusinessSaveData business in data.businesses)
            {
                business.id ??= string.Empty;
            }
        }
    }
}
