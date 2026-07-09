using System;
using ClickToEarn.Views;
using UnityEngine;

namespace ClickToEarn.Components
{
    [Serializable]
    public struct RevenueComponent
    {
        [Header("Basic data")]
        public float revenuePerSecond;
        [Min(1)] public int level;
        public BusinessView businessView;

        [Header("Unlock data")]
        public bool isAvailable;
        public float priceToOpen;

        [Header("Small improve data")]
        public bool isSmallImproved;
        [Min(0f)] public float smallImprovementPrice;
        [Min(0f)] public float smallImprovementPercent;

        [Header("Huge improve data")]
        public bool isHugeImproved;
        [Min(0f)] public float hugeImprovementPrice;
        [Min(0f)] public float hugeImprovementPercent;

        public float GetTotalRevenuePerSecond()
        {
            float coeff_1 = isSmallImproved ? smallImprovementPercent / 100f : 0f;
            float coeff_2 = isHugeImproved ? hugeImprovementPercent / 100f : 0f;
            return level * revenuePerSecond * (1 + coeff_1 + 1 * coeff_2);
        }
    }
}