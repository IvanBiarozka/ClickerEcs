using System;
using ClickToEarn.Data;
using ClickToEarn.Economy;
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

        [Header("Improve data")]
        public bool isAvailable;
        public bool isSmallImproved;
        public bool isHugeImproved;

        public float TotalRevenuePerSecond =>
            EconomyFormulas.RevenuePerSecond(businessDataContainer.RevenuePerSecond, level,
                businessDataContainer.SmallImprovementPercent, isSmallImproved,
                businessDataContainer.HugeImprovementPercent, isHugeImproved);

        public float LevelUpPrice => EconomyFormulas.LevelUpPrice(businessDataContainer.PriceToOpen, level);
    }
}