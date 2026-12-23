using ClickToEarn.Components;
using Leopotam.EcsLite;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>Shared read-only income math over business entities.</summary>
    public static class IncomeQueries
    {
        /// <summary>Sum of revenue per second of all unlocked businesses.</summary>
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
    }
}
