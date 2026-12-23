using UnityEngine;

namespace ClickToEarn.Components
{
    [System.Serializable]
    public struct BankComponent
    {
        [Min(0f)] public double bankBalance;
    }
}
