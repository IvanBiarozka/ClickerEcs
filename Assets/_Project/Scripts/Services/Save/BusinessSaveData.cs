using System;

namespace ClickToEarn.Services.Save
{
    /// <summary>
    /// Outstanding parameters of a single business, persisted to disk.
    /// Only the values that change at runtime are saved; the shared
    /// <see cref="BusinessDataContainer"/> and view references are rebuilt from the scene.
    /// </summary>
    [Serializable]
    public class BusinessSaveData
    {
        /// <summary><see cref="Data.BusinessDataContainer.Id"/>; empty in saves written before IDs existed.</summary>
        public string id;
        public int level;
        public bool isAvailable;
        public bool isSmallImproved;
        public bool isHugeImproved;
        public bool hasManager;
    }
}
