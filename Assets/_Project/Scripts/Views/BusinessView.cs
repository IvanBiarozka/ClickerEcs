using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Passive UI of one business. Every setter is idempotent, so
    /// <see cref="Systems.View.BusinessViewSystem"/> can re-render the whole state on any change.
    /// </summary>
    public class BusinessView : MonoBehaviour
    {
        [field: SerializeField] public Button smallImprovementButton { get; private set; }
        [field: SerializeField] public Button hugeImprovementButton { get; private set; }
        [field: SerializeField] public Button unlockButton { get; private set; }
        [field: SerializeField] public Button lvlUpButton { get; private set;}
        [field: SerializeField] public Button HireManagerButton { get; private set; }
        [SerializeField] private GameObject lockPanel;
        [SerializeField] private TextMeshProUGUI revenueText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI smallImproveText;
        [SerializeField] private TextMeshProUGUI hugeImproveText;
        [SerializeField] private TextMeshProUGUI unlockText;
        [SerializeField] private TextMeshProUGUI lvlUpText;
        [SerializeField] private Slider lvlSlider;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI managerText;

        private CachedText _smallImprove;
        private CachedText _hugeImprove;
        private CachedText _unlock;
        private CachedText _lvlUp;
        private CachedText _level;
        private CachedText _revenue;
        private CachedText _manager;

        // Texts go through CachedText: with a manager the card is re-rendered every frame it levels up,
        // so string formatting here would allocate every frame. Created lazily (Awake does not run in EditMode tests).
        public void SetSmallImprovePrice(double price) =>
            Cached(ref _smallImprove, smallImproveText).Begin().Append("Improve\n ").AppendMoney(price).Append('$').Commit();

        public void SetHugeImprovePrice(double price) =>
            Cached(ref _hugeImprove, hugeImproveText).Begin().Append("Improve\n ").AppendMoney(price).Append('$').Commit();

        public void SetUnlockPrice(double price) =>
            Cached(ref _unlock, unlockText).Begin().Append("Unlock\n ").AppendMoney(price).Append('$').Commit();

        public void SetLevelUpPrice(double price) =>
            Cached(ref _lvlUp, lvlUpText).Begin().Append("Level up\n ").AppendMoney(price).Append('$').Commit();

        public void SetLevelText(int level) =>
            Cached(ref _level, levelText).Begin().Append("Level: ").AppendInt(level).Commit();

        public void SetRevenueText(double revenue) =>
            Cached(ref _revenue, revenueText).Begin().Append("Revenue:\n ").AppendMoney(revenue).Append("$/s").Commit();

        public void UpdateLevelSlider(int level, int maxLevel) => lvlSlider.value = (float)level / maxLevel;

        public void SetSmallImprovementBought(bool isBought) => smallImprovementButton.interactable = !isBought;

        public void SetHugeImprovementBought(bool isBought) => hugeImprovementButton.interactable = !isBought;

        public void SetLevelUpAvailable(bool isAvailable) => lvlUpButton.interactable = isAvailable;

        public void SetTitle(string title)
        {
            if (!ReferenceEquals(titleText.text, title))
                titleText.text = title;
        }

        /// <summary>Hire button shows the price until a manager is hired; disabled while the business is locked.</summary>
        public void SetManager(bool isHired, double price, bool canHire)
        {
            CachedText text = Cached(ref _manager, managerText).Begin();
            if (isHired)
                text.Append("Manager hired");
            else
                text.Append("Hire manager\n ").AppendMoney(price).Append('$');
            text.Commit();
            HireManagerButton.interactable = !isHired && canHire;
        }

        public void SetUnlocked(bool isUnlocked)
        {
            if (lockPanel.activeSelf == isUnlocked)
                lockPanel.SetActive(!isUnlocked);
            unlockButton.interactable = !isUnlocked;
        }

        private static CachedText Cached(ref CachedText cached, TMP_Text text) => cached ??= new CachedText(text);
    }
}
