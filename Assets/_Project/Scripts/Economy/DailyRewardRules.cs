using System;

namespace ClickToEarn.Economy
{
    /// <summary>
    /// Daily reward rules on UTC calendar days: one claim per day; claiming on the next
    /// day grows the streak (up to a cap), skipping a day resets it to 1.
    /// </summary>
    public static class DailyRewardRules
    {
        /// <param name="lastClaimTicks">UTC ticks of the last claim, 0 if never claimed.</param>
        public static bool IsAvailable(long lastClaimTicks, DateTime utcNow) =>
            lastClaimTicks <= 0 || utcNow.Date > new DateTime(lastClaimTicks, DateTimeKind.Utc).Date;

        /// <summary>Streak day the next claim would be on.</summary>
        public static int NextStreak(long lastClaimTicks, int streak, DateTime utcNow, int maxStreak)
        {
            if (lastClaimTicks <= 0)
                return 1;

            bool claimedYesterday = new DateTime(lastClaimTicks, DateTimeKind.Utc).Date == utcNow.Date.AddDays(-1);
            return claimedYesterday ? Math.Min(streak + 1, maxStreak) : 1;
        }

        public static double Reward(double revenuePerSecond, double revenueMinutes, double minimum, int streakDay) =>
            Math.Max(minimum, revenuePerSecond * revenueMinutes * 60.0) * streakDay;

        /// <summary>Time until the next UTC midnight, when a new claim becomes possible.</summary>
        public static TimeSpan TimeUntilNext(DateTime utcNow) => utcNow.Date.AddDays(1) - utcNow;
    }
}
