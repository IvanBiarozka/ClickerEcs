using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Economy;
using Leopotam.EcsLite;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>Shared income math over business and bank entities.</summary>
    public static class IncomeQueries
    {
        /// <summary>Sum of revenue per second of all unlocked businesses, before the prestige bonus.</summary>
        public static double TotalRevenuePerSecond(EcsFilter revenueFilter, EcsPool<RevenueComponent> revenuePool)
        {
            double total = 0;
            foreach (int entity in revenueFilter)
            {
                ref RevenueComponent revenue = ref revenuePool.Get(entity);
                if (revenue.isAvailable)
                {
                    total += revenue.TotalRevenuePerSecond;
                }
            }
            return total;
        }

        /// <summary>Prestige revenue multiplier of a bank; 1 if it has no <see cref="PrestigeComponent"/>.</summary>
        public static double PrestigeMultiplier(int bankEntity, EcsPool<PrestigeComponent> prestigePool, GameConfig config) =>
            prestigePool.Has(bankEntity)
                ? EconomyFormulas.PrestigeMultiplier(prestigePool.Get(bankEntity).points, config.PrestigeBonusPercentPerPoint)
                : 1.0;

        /// <summary>Adds business income to the balance and to the lifetime / since-reset totals.</summary>
        public static void Credit(ref BankComponent bank, double income)
        {
            bank.bankBalance += income;
            bank.totalEarned += income;
            bank.earnedSinceReset += income;
        }
    }
}
