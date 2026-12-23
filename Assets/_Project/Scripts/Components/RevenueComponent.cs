using ClickToEarn.Data;
using ClickToEarn.Economy;

namespace ClickToEarn.Components
{
    /// <summary>
    /// State of one business. Created by <see cref="Systems.Gameplay.SpawnBusinessesSystem"/>
    /// from <see cref="GameConfig.Businesses"/>.
    /// </summary>
    public struct RevenueComponent
    {
        public BusinessDataContainer businessDataContainer;
        public int level;
        public bool isAvailable;
        public bool isSmallImproved;
        public bool isHugeImproved;
        public bool hasManager;

        public double TotalRevenuePerSecond =>
            EconomyFormulas.RevenuePerSecond(businessDataContainer.RevenuePerSecond, level,
                businessDataContainer.SmallImprovementPercent, isSmallImproved,
                businessDataContainer.HugeImprovementPercent, isHugeImproved);

        public double LevelUpPrice =>
            EconomyFormulas.LevelUpPrice(businessDataContainer.PriceToOpen, businessDataContainer.PriceGrowth, level);

        public bool IsMaxLevel => level >= businessDataContainer.MaxLevel;
    }
}
