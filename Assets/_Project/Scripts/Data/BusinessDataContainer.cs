using UnityEngine;

namespace ClickToEarn.Data
{
    [CreateAssetMenu(fileName = "BusinessDataContainer", menuName = "Scriptable Objects/Business Data Container")]
    public class BusinessDataContainer : ScriptableObject
    {
        [Header("Basic data")]
        [field:SerializeField] [Min(0f)] public float RevenuePerSecond {get; private set;}
        [field:SerializeField] [Min(0f)] public float BaseLevelUpPrice {get; private set;}

        [Header("Prices data")]
        [field:SerializeField] [Min(0f)] public float PriceToOpen {get; private set;}
        [field:SerializeField] [Min(0f)] public float SmallImprovementPrice {get; private set;}
        [field:SerializeField] [Min(0f)] public float HugeImprovementPrice {get; private set;}

        [Header("Improve percent")]
        [field:SerializeField] [Min(0f)] public float SmallImprovementPercent {get; private set;}
        [field:SerializeField] [Min(0f)] public float HugeImprovementPercent {get; private set;}
    }
}