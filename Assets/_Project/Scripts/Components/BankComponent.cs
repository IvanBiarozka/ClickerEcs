using UnityEngine;

namespace ClickToEarn.Components
{
    [System.Serializable]
    public struct BankComponent
    {
        [Min(0f)] public double bankBalance;
        [Tooltip("Everything ever earned from businesses; never resets.")]
        public double totalEarned;
        [Tooltip("Earned from businesses since the last prestige; drives prestige points.")]
        public double earnedSinceReset;
    }
}
