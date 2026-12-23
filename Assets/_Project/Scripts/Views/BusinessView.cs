using ClickToEarn.Economy;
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

        public void SetSmallImprovePrice(double price) => smallImproveText.text = $"Improve\n {MoneyFormatter.ToString(price)}$";

        public void SetHugeImprovePrice(double price) => hugeImproveText.text = $"Improve\n {MoneyFormatter.ToString(price)}$";

        public void SetUnlockPrice(double price) => unlockText.text = $"Unlock\n {MoneyFormatter.ToString(price)}$";

        public void SetLevelUpPrice(double price) => lvlUpText.text = $"Level up\n {MoneyFormatter.ToString(price)}$";

        public void SetLevelText(int level) => levelText.text = $"Level: {level}";

        public void SetRevenueText(double revenue) => revenueText.text = $"Revenue:\n {MoneyFormatter.ToString(revenue)}$/s";

        public void UpdateLevelSlider(int level, int maxLevel) => lvlSlider.value = (float)level / maxLevel;

        public void SetSmallImprovementBought(bool isBought) => smallImprovementButton.interactable = !isBought;

        public void SetHugeImprovementBought(bool isBought) => hugeImprovementButton.interactable = !isBought;

        public void SetLevelUpAvailable(bool isAvailable) => lvlUpButton.interactable = isAvailable;

        public void SetTitle(string title) => titleText.text = title;

        /// <summary>Hire button shows the price until a manager is hired; disabled while the business is locked.</summary>
        public void SetManager(bool isHired, double price, bool canHire)
        {
            managerText.text = isHired ? "Manager hired" : $"Hire manager\n {MoneyFormatter.ToString(price)}$";
            HireManagerButton.interactable = !isHired && canHire;
        }

        public void SetUnlocked(bool isUnlocked)
        {
            lockPanel.SetActive(!isUnlocked);
            unlockButton.interactable = !isUnlocked;
        }
    }
}
