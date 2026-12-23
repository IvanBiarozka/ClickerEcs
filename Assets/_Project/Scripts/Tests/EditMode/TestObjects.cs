using System.Collections.Generic;
using ClickToEarn.Data;
using ClickToEarn.Views;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Builds configs and views with all serialized references wired, so systems that
    /// talk to views directly can run in EditMode tests. Tracks everything it creates;
    /// call <see cref="DestroyAll"/> in TearDown.
    /// </summary>
    public sealed class TestObjects
    {
        private readonly List<Object> _created = new List<Object>();
        private int _nextBusinessId;

        /// <param name="id">Save key; a unique one is generated when null.</param>
        public BusinessDataContainer CreateBusinessData(
            string id = null,
            double revenuePerSecond = 1,
            int maxLevel = 10,
            double priceToOpen = 10,
            double priceGrowth = 2,
            double smallImprovementPrice = 50,
            double hugeImprovementPrice = 100,
            double managerPrice = 100,
            string displayName = "Test Business",
            bool isUnlockedAtStart = false,
            float smallImprovementPercent = 50f,
            float hugeImprovementPercent = 100f)
        {
            BusinessDataContainer data = ScriptableObject.CreateInstance<BusinessDataContainer>();
            _created.Add(data);

            SerializedObject so = new SerializedObject(data);
            so.FindProperty(BackingField(nameof(BusinessDataContainer.Id))).stringValue =
                id ?? $"test_business_{_nextBusinessId++}";
            SetDouble(so, BackingField(nameof(BusinessDataContainer.RevenuePerSecond)), revenuePerSecond);
            so.FindProperty(BackingField(nameof(BusinessDataContainer.MaxLevel))).intValue = maxLevel;
            SetDouble(so, BackingField(nameof(BusinessDataContainer.PriceToOpen)), priceToOpen);
            SetDouble(so, BackingField(nameof(BusinessDataContainer.PriceGrowth)), priceGrowth);
            SetDouble(so, BackingField(nameof(BusinessDataContainer.SmallImprovementPrice)), smallImprovementPrice);
            SetDouble(so, BackingField(nameof(BusinessDataContainer.HugeImprovementPrice)), hugeImprovementPrice);
            SetDouble(so, BackingField(nameof(BusinessDataContainer.ManagerPrice)), managerPrice);
            so.FindProperty(BackingField(nameof(BusinessDataContainer.DisplayName))).stringValue = displayName;
            so.FindProperty(BackingField(nameof(BusinessDataContainer.IsUnlockedAtStart))).boolValue = isUnlockedAtStart;
            SetFloat(so, BackingField(nameof(BusinessDataContainer.SmallImprovementPercent)), smallImprovementPercent);
            SetFloat(so, BackingField(nameof(BusinessDataContainer.HugeImprovementPercent)), hugeImprovementPercent);
            so.ApplyModifiedPropertiesWithoutUndo();

            return data;
        }

        /// <summary>Game config with defaults; tweak via <see cref="SetConfigValue"/>.</summary>
        public GameConfig CreateGameConfig()
        {
            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            _created.Add(config);
            return config;
        }

        /// <summary>Sets an auto-property backed config value, e.g. <c>SetConfigValue(config, nameof(GameConfig.AutosaveIntervalSeconds), 10f)</c>.</summary>
        public static void SetConfigValue(Object target, string propertyName, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(BackingField(propertyName));
            if (property.propertyType == SerializedPropertyType.Integer)
                property.intValue = (int)value;
            else if (property.numericType == SerializedPropertyNumericType.Double)
                property.doubleValue = value;
            else
                property.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetBusinesses(GameConfig config, params BusinessDataContainer[] businesses)
        {
            typeof(GameConfig)
                .GetField("businesses", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(config, businesses);
        }

        public static void SetAchievements(GameConfig config, params AchievementDefinition[] achievements)
        {
            typeof(GameConfig)
                .GetField("achievements", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(config, achievements);
        }

        public static AchievementDefinition Achievement(string id, AchievementType type, double target) =>
            new AchievementDefinition { id = id, title = id, type = type, target = target };

        public AchievementsView CreateAchievementsView(out TextMeshProUGUI listText)
        {
            GameObject root = Track(new GameObject("AchievementsView"));
            AchievementsView view = root.AddComponent<AchievementsView>();
            listText = CreateChild<TextMeshProUGUI>(root, "List");
            SerializedObject so = new SerializedObject(view);
            so.FindProperty("listText").objectReferenceValue = listText;
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        public TestBusinessView CreateBusinessView()
        {
            GameObject root = Track(new GameObject("BusinessView"));
            BusinessView view = root.AddComponent<BusinessView>();

            TestBusinessView result = new TestBusinessView
            {
                View = view,
                SmallImprovementButton = CreateChild<Button>(root, "SmallImprove"),
                HugeImprovementButton = CreateChild<Button>(root, "HugeImprove"),
                UnlockButton = CreateChild<Button>(root, "Unlock"),
                LvlUpButton = CreateChild<Button>(root, "LvlUp"),
                HireManagerButton = CreateChild<Button>(root, "HireManager"),
                TitleText = CreateChild<TextMeshProUGUI>(root, "TitleText"),
                ManagerText = CreateChild<TextMeshProUGUI>(root, "ManagerText"),
                LockPanel = CreateChild<RectTransform>(root, "LockPanel").gameObject,
                RevenueText = CreateChild<TextMeshProUGUI>(root, "RevenueText"),
                LevelText = CreateChild<TextMeshProUGUI>(root, "LevelText"),
                LvlUpText = CreateChild<TextMeshProUGUI>(root, "LvlUpText"),
                LvlSlider = CreateChild<Slider>(root, "LvlSlider")
            };

            SerializedObject so = new SerializedObject(view);
            so.FindProperty(BackingField(nameof(BusinessView.smallImprovementButton))).objectReferenceValue = result.SmallImprovementButton;
            so.FindProperty(BackingField(nameof(BusinessView.hugeImprovementButton))).objectReferenceValue = result.HugeImprovementButton;
            so.FindProperty(BackingField(nameof(BusinessView.unlockButton))).objectReferenceValue = result.UnlockButton;
            so.FindProperty(BackingField(nameof(BusinessView.lvlUpButton))).objectReferenceValue = result.LvlUpButton;
            so.FindProperty(BackingField(nameof(BusinessView.HireManagerButton))).objectReferenceValue = result.HireManagerButton;
            so.FindProperty("titleText").objectReferenceValue = result.TitleText;
            so.FindProperty("managerText").objectReferenceValue = result.ManagerText;
            so.FindProperty("lockPanel").objectReferenceValue = result.LockPanel;
            so.FindProperty("revenueText").objectReferenceValue = result.RevenueText;
            so.FindProperty("levelText").objectReferenceValue = result.LevelText;
            so.FindProperty("smallImproveText").objectReferenceValue = CreateChild<TextMeshProUGUI>(root, "SmallImproveText");
            so.FindProperty("hugeImproveText").objectReferenceValue = CreateChild<TextMeshProUGUI>(root, "HugeImproveText");
            so.FindProperty("unlockText").objectReferenceValue = CreateChild<TextMeshProUGUI>(root, "UnlockText");
            so.FindProperty("lvlUpText").objectReferenceValue = result.LvlUpText;
            so.FindProperty("lvlSlider").objectReferenceValue = result.LvlSlider;
            so.ApplyModifiedPropertiesWithoutUndo();

            return result;
        }

        public TestOfflineIncomeView CreateOfflineIncomeView()
        {
            GameObject root = Track(new GameObject("OfflineIncomeView"));
            OfflineIncomeView view = root.AddComponent<OfflineIncomeView>();
            TestOfflineIncomeView result = new TestOfflineIncomeView
            {
                View = view,
                Window = CreateChild<RectTransform>(root, "Window").gameObject,
                MessageText = CreateChild<TextMeshProUGUI>(root, "Message"),
                CloseButton = CreateChild<Button>(root, "Close")
            };
            result.Window.SetActive(false);

            SerializedObject so = new SerializedObject(view);
            so.FindProperty("window").objectReferenceValue = result.Window;
            so.FindProperty("messageText").objectReferenceValue = result.MessageText;
            so.FindProperty("closeButton").objectReferenceValue = result.CloseButton;
            so.ApplyModifiedPropertiesWithoutUndo();
            return result;
        }

        public TestPrestigeView CreatePrestigeView()
        {
            GameObject root = Track(new GameObject("PrestigeView"));
            PrestigeView view = root.AddComponent<PrestigeView>();
            TestPrestigeView result = new TestPrestigeView
            {
                View = view,
                Button = CreateChild<Button>(root, "PrestigeButton"),
                InfoText = CreateChild<TextMeshProUGUI>(root, "Info"),
                ButtonText = CreateChild<TextMeshProUGUI>(root, "ButtonText")
            };

            SerializedObject so = new SerializedObject(view);
            so.FindProperty(BackingField(nameof(PrestigeView.PrestigeButton))).objectReferenceValue = result.Button;
            so.FindProperty("infoText").objectReferenceValue = result.InfoText;
            so.FindProperty("buttonText").objectReferenceValue = result.ButtonText;
            so.ApplyModifiedPropertiesWithoutUndo();
            return result;
        }

        public DailyRewardView CreateDailyRewardView(out Button button, out TextMeshProUGUI text)
        {
            GameObject root = Track(new GameObject("DailyRewardView"));
            DailyRewardView view = root.AddComponent<DailyRewardView>();
            button = CreateChild<Button>(root, "ClaimButton");
            text = CreateChild<TextMeshProUGUI>(root, "Text");
            SerializedObject so = new SerializedObject(view);
            so.FindProperty(BackingField(nameof(DailyRewardView.ClaimButton))).objectReferenceValue = button;
            so.FindProperty("buttonText").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        public MoneyView CreateMoneyView()
        {
            GameObject go = Track(new GameObject("MoneyView"));
            MoneyView view = go.AddComponent<MoneyView>();

            SerializedObject so = new SerializedObject(view);
            so.FindProperty("_moneyText").objectReferenceValue = go.GetComponent<TextMeshProUGUI>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }

        public void DestroyAll()
        {
            foreach (Object obj in _created)
            {
                if (obj != null)
                    Object.DestroyImmediate(obj);
            }

            _created.Clear();
        }

        private T CreateChild<T>(GameObject parent, string name) where T : Component
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent.transform, false);
            return child.GetComponent<T>() ?? child.AddComponent<T>();
        }

        private GameObject Track(GameObject go)
        {
            _created.Add(go);
            return go;
        }

        private static void SetFloat(SerializedObject so, string path, float value) =>
            so.FindProperty(path).floatValue = value;

        private static void SetDouble(SerializedObject so, string path, double value) =>
            so.FindProperty(path).doubleValue = value;

        private static string BackingField(string propertyName) => $"<{propertyName}>k__BackingField";
    }

    public sealed class TestBusinessView
    {
        public BusinessView View;
        public Button SmallImprovementButton;
        public Button HugeImprovementButton;
        public Button UnlockButton;
        public Button LvlUpButton;
        public Button HireManagerButton;
        public TextMeshProUGUI TitleText;
        public TextMeshProUGUI ManagerText;
        public GameObject LockPanel;
        public TextMeshProUGUI RevenueText;
        public TextMeshProUGUI LevelText;
        public TextMeshProUGUI LvlUpText;
        public Slider LvlSlider;
    }

    public sealed class TestOfflineIncomeView
    {
        public OfflineIncomeView View;
        public GameObject Window;
        public TextMeshProUGUI MessageText;
        public Button CloseButton;
    }

    public sealed class TestPrestigeView
    {
        public PrestigeView View;
        public Button Button;
        public TextMeshProUGUI InfoText;
        public TextMeshProUGUI ButtonText;
    }
}
