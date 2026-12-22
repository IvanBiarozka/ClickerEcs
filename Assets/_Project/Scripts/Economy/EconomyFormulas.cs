namespace ClickToEarn.Economy
{
    /// <summary>
    /// Pure balance formulas. Kept out of components so they can be tested and
    /// tuned (e.g. exponential prices, big numbers) in one place.
    /// </summary>
    public static class EconomyFormulas
    {
        /// <summary>
        /// Income per second: base revenue scaled by level, plus additive bonuses
        /// from purchased improvements (percent values, 50 = +50%).
        /// </summary>
        public static float RevenuePerSecond(float baseRevenue, int level,
            float smallImprovementPercent, bool isSmallImproved,
            float hugeImprovementPercent, bool isHugeImproved)
        {
            float bonusPercent = (isSmallImproved ? smallImprovementPercent : 0f)
                + (isHugeImproved ? hugeImprovementPercent : 0f);

            return level * baseRevenue * (1f + bonusPercent / 100f);
        }

        /// <summary>Price to go from <paramref name="currentLevel"/> to the next one.</summary>
        public static float LevelUpPrice(float priceToOpen, int currentLevel) =>
            (currentLevel + 1) * priceToOpen;
    }
}
