using System;

namespace ClickToEarn.Economy
{
    /// <summary>
    /// Pure balance formulas. Kept out of components so they can be tested and
    /// tuned in one place. Money is <c>double</c>: enough range for idle-game numbers.
    /// </summary>
    public static class EconomyFormulas
    {
        /// <summary>
        /// Income per second: base revenue scaled by level, plus additive bonuses
        /// from purchased improvements (percent values, 50 = +50%).
        /// </summary>
        public static double RevenuePerSecond(double baseRevenue, int level,
            float smallImprovementPercent, bool isSmallImproved,
            float hugeImprovementPercent, bool isHugeImproved)
        {
            double bonusPercent = (isSmallImproved ? smallImprovementPercent : 0f)
                + (isHugeImproved ? hugeImprovementPercent : 0f);

            return level * baseRevenue * (1.0 + bonusPercent / 100.0);
        }

        /// <summary>
        /// Price to go from <paramref name="currentLevel"/> to the next one:
        /// <c>priceToOpen × growth^currentLevel</c> (the classic idle-game curve).
        /// </summary>
        public static double LevelUpPrice(double priceToOpen, double growth, int currentLevel) =>
            priceToOpen * Math.Pow(growth, currentLevel);

        /// <summary>Prestige points a reset would grant: <c>floor(sqrt(earned / earningsPerPoint))</c>.</summary>
        public static long PrestigePointsFor(double earnedSinceReset, double earningsPerPoint) =>
            earnedSinceReset <= 0 ? 0 : (long)Math.Floor(Math.Sqrt(earnedSinceReset / earningsPerPoint));

        /// <summary>Revenue multiplier from prestige points: <c>1 + points × bonus%</c>.</summary>
        public static double PrestigeMultiplier(long points, float bonusPercentPerPoint) =>
            1.0 + points * bonusPercentPerPoint / 100.0;
    }
}
