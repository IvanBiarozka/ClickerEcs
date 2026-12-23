using ClickToEarn.Attributes;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ClickToEarn.Data
{
    [CreateAssetMenu(fileName = "BusinessDataContainer", menuName = "Scriptable Objects/Business Data Container")]
    public class BusinessDataContainer : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Save key. Generated automatically from the asset GUID, cannot be edited.")]
        [field:SerializeField] [field:ReadOnly] public string Id {get; private set;}
        [field:SerializeField] public string DisplayName {get; private set;}
        [Tooltip("Open from the start of a new game (and after a prestige reset).")]
        [field:SerializeField] public bool IsUnlockedAtStart {get; private set;}

        [Header("Basic data")]
        [field:SerializeField] [Min(0f)] public double RevenuePerSecond {get; private set;}
        [field:SerializeField] [Min(1)] public int MaxLevel {get; private set;}

        [Header("Prices data")]
        [field:SerializeField] [Min(0f)] public double PriceToOpen {get; private set;}
        [Tooltip("Level up price multiplier per level: price = PriceToOpen × PriceGrowth^level.")]
        [field:SerializeField] [Min(1f)] public double PriceGrowth {get; private set;} = 1.15;
        [field:SerializeField] [Min(0f)] public double SmallImprovementPrice {get; private set;}
        [field:SerializeField] [Min(0f)] public double HugeImprovementPrice {get; private set;}
        [Tooltip("A hired manager buys level ups automatically whenever the bank can afford them.")]
        [field:SerializeField] [Min(0f)] public double ManagerPrice {get; private set;}

        [Header("Improve percent")]
        [field:SerializeField] [Min(0f)] public float SmallImprovementPercent {get; private set;}
        [field:SerializeField] [Min(0f)] public float HugeImprovementPercent {get; private set;}

#if UNITY_EDITOR
        /// <summary>
        /// Keeps <see cref="Id"/> equal to the asset GUID: unique per asset, stable across
        /// renames and moves, and a duplicated asset (Ctrl+D) gets a new one. Manual edits
        /// are reverted. Objects that are not saved as assets (e.g. in tests) are left alone.
        /// </summary>
        private void OnValidate()
        {
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(this, out string guid, out long _)
                || string.IsNullOrEmpty(guid)
                || Id == guid)
                return;

            if (!string.IsNullOrEmpty(Id))
            {
                Debug.Log($"[BusinessDataContainer] '{name}': Id '{Id}' replaced with asset GUID '{guid}'.", this);
            }

            Id = guid;
            EditorUtility.SetDirty(this);
        }
#endif
    }
}
