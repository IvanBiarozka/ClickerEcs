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
        [Tooltip("Save key. Taken from the asset GUID once and then frozen; cannot be edited.")]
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
        /// Keeps <see cref="Id"/> a stable, unique save key without manual editing:
        /// <list type="bullet">
        /// <item>empty (new asset) → the asset GUID;</item>
        /// <item>already used by another config (a Ctrl+D duplicate copies the id) → this asset's own GUID;</item>
        /// <item>not GUID-shaped (32 hex chars, e.g. edited in the Debug inspector or YAML) → the asset GUID;</item>
        /// <item>otherwise kept, even if it differs from the GUID: the .meta was lost or recreated and the
        /// asset got a new GUID, but saves still refer to the old id. "Frozen" ids keep that progress.</item>
        /// </list>
        /// Objects that are not saved as assets (e.g. in tests) are left alone.
        /// </summary>
        private void OnValidate()
        {
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(this, out string guid, out long _)
                || string.IsNullOrEmpty(guid)
                || Id == guid)
                return;

            string reason = string.IsNullOrEmpty(Id) ? null
                : !IsGuidShaped(Id) ? "is not GUID-shaped"
                : IsIdUsedByAnotherConfig(Id, guid) ? "is already used by another config (duplicated asset?)"
                : null;

            if (!string.IsNullOrEmpty(Id) && reason == null)
                return;

            if (reason != null)
            {
                Debug.Log($"[BusinessDataContainer] '{name}': Id '{Id}' {reason}; replaced with asset GUID '{guid}'.", this);
            }
            Id = guid;
            EditorUtility.SetDirty(this);
        }

        private static bool IsGuidShaped(string id)
        {
            if (id.Length != 32)
                return false;
            foreach (char c in id)
            {
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))
                    return false;
            }
            return true;
        }

        private static bool IsIdUsedByAnotherConfig(string id, string ownGuid)
        {
            foreach (string otherGuid in AssetDatabase.FindAssets("t:" + nameof(BusinessDataContainer)))
            {
                if (otherGuid == ownGuid)
                    continue;

                BusinessDataContainer other = AssetDatabase.LoadAssetAtPath<BusinessDataContainer>(AssetDatabase.GUIDToAssetPath(otherGuid));
                if (other != null && other.Id == id)
                    return true;
            }
            return false;
        }
#endif
    }
}
