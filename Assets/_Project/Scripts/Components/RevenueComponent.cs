using System;
using ClickToEarn.Data;
using ClickToEarn.Views;
using UnityEngine;

namespace ClickToEarn.Components
{
    [Serializable]
    public struct RevenueComponent
    {
        public BusinessDataContainer businessDataContainer;
        public BusinessView businessView;
        [Min(1)] public int level; 

        [Header("Unlock data")]
        public bool isAvailable;
        public bool isSmallImproved;
        public bool isHugeImproved;

        public float TotalRevenuePerSecond =>
        
            //float coeff_1 = isSmallImproved ? businessDataContainer.SmallImprovementPercent / 100f : 0f;
            //float coeff_2 = isHugeImproved ? businessDataContainer.HugeImprovementPercent / 100f : 0f;
            level * businessDataContainer.RevenuePerSecond 
                * (1 + businessDataContainer.SmallImprovementPercent * Convert.ToInt16(isSmallImproved) / 100f 
                    + 1 + businessDataContainer.HugeImprovementPercent * Convert.ToInt16(isHugeImproved) / 100f);

        public float LevelUpPrice => (level + 1) * businessDataContainer.BaseLevelUpPrice;
        
    }
}