using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClickToEarn.Data;
using UnityEditor;
using UnityEngine;

namespace ClickToEarn.Balance
{
    /// <summary>
    /// Menu: Tools → Balance. Export writes all business configs to
    /// <see cref="CsvPath"/>; Import updates existing configs (matched by asset name) and
    /// creates new ones in <see cref="DataFolder"/>. Edit the CSV in any spreadsheet in between.
    /// </summary>
    public static class BalanceTools
    {
        public const string DataFolder = "Assets/_Project/Data";
        public const string CsvPath = DataFolder + "/Balance/businesses.csv";

        [MenuItem("Tools/Balance/Export Businesses To CSV")]
        public static void Export()
        {
            List<BusinessBalanceRow> rows = FindConfigs().Select(ToRow).ToList();
            Directory.CreateDirectory(Path.GetDirectoryName(CsvPath));
            File.WriteAllText(CsvPath, BusinessBalanceCsv.Write(rows));
            AssetDatabase.ImportAsset(CsvPath);
            Debug.Log($"[BalanceTools] Exported {rows.Count} business(es) to {CsvPath}");
        }

        [MenuItem("Tools/Balance/Import Businesses From CSV")]
        public static void Import()
        {
            List<BusinessBalanceRow> rows = BusinessBalanceCsv.Parse(File.ReadAllText(CsvPath));
            int created = 0;
            foreach (BusinessBalanceRow row in rows)
            {
                string path = $"{DataFolder}/{row.Asset}.asset";
                BusinessDataContainer config = AssetDatabase.LoadAssetAtPath<BusinessDataContainer>(path);
                if (config == null)
                {
                    config = ScriptableObject.CreateInstance<BusinessDataContainer>();
                    AssetDatabase.CreateAsset(config, path);
                    created++;
                }
                Apply(row, config);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[BalanceTools] Imported {rows.Count} business(es) from {CsvPath}, {created} new");
        }

        public static void Apply(BusinessBalanceRow row, BusinessDataContainer config)
        {
            SerializedObject so = new SerializedObject(config);
            so.FindProperty(Field(nameof(BusinessDataContainer.DisplayName))).stringValue = row.DisplayName;
            so.FindProperty(Field(nameof(BusinessDataContainer.IsUnlockedAtStart))).boolValue = row.UnlockedAtStart;
            so.FindProperty(Field(nameof(BusinessDataContainer.RevenuePerSecond))).doubleValue = row.RevenuePerSecond;
            so.FindProperty(Field(nameof(BusinessDataContainer.MaxLevel))).intValue = row.MaxLevel;
            so.FindProperty(Field(nameof(BusinessDataContainer.PriceToOpen))).doubleValue = row.PriceToOpen;
            so.FindProperty(Field(nameof(BusinessDataContainer.PriceGrowth))).doubleValue = row.PriceGrowth;
            so.FindProperty(Field(nameof(BusinessDataContainer.SmallImprovementPrice))).doubleValue = row.SmallImprovementPrice;
            so.FindProperty(Field(nameof(BusinessDataContainer.HugeImprovementPrice))).doubleValue = row.HugeImprovementPrice;
            so.FindProperty(Field(nameof(BusinessDataContainer.SmallImprovementPercent))).floatValue = row.SmallImprovementPercent;
            so.FindProperty(Field(nameof(BusinessDataContainer.HugeImprovementPercent))).floatValue = row.HugeImprovementPercent;
            so.FindProperty(Field(nameof(BusinessDataContainer.ManagerPrice))).doubleValue = row.ManagerPrice;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(config);
        }

        public static BusinessBalanceRow ToRow(BusinessDataContainer config) => new BusinessBalanceRow
        {
            Asset = config.name,
            DisplayName = config.DisplayName,
            UnlockedAtStart = config.IsUnlockedAtStart,
            RevenuePerSecond = config.RevenuePerSecond,
            MaxLevel = config.MaxLevel,
            PriceToOpen = config.PriceToOpen,
            PriceGrowth = config.PriceGrowth,
            SmallImprovementPrice = config.SmallImprovementPrice,
            HugeImprovementPrice = config.HugeImprovementPrice,
            SmallImprovementPercent = config.SmallImprovementPercent,
            HugeImprovementPercent = config.HugeImprovementPercent,
            ManagerPrice = config.ManagerPrice
        };

        private static IEnumerable<BusinessDataContainer> FindConfigs() =>
            AssetDatabase.FindAssets("t:" + nameof(BusinessDataContainer), new[] { DataFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => path)
                .Select(AssetDatabase.LoadAssetAtPath<BusinessDataContainer>);

        private static string Field(string propertyName) => $"<{propertyName}>k__BackingField";
    }
}
