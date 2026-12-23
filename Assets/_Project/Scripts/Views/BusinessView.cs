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
        [SerializeField] private GameObject lockPanel;
        [SerializeField] private TextMeshProUGUI revenueText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI smallImproveText;
        [SerializeField] private TextMeshProUGUI hugeImproveText;
        [SerializeField] private TextMeshProUGUI unlockText;
        [SerializeField] private TextMeshProUGUI lvlUpText;
        [SerializeField] private Slider lvlSlider;

        public void SetSmallImprovePrice(float price) => smallImproveText.text = $"Improve\n {price}$";

        public void SetHugeImprovePrice(float price) => hugeImproveText.text = $"Improve\n {price}$";

        public void SetUnlockPrice(float price) => unlockText.text = $"Unlock\n {price}$";

        public void SetLevelUpPrice(float price) => lvlUpText.text = $"Level up\n {price}$";

        public void SetLevelText(int level) => levelText.text = $"Level: {level}";

        public void SetRevenueText(float revenue) => revenueText.text = $"Revenue:\n {revenue:F1}$";

        public void UpdateLevelSlider(int level, int maxLevel) => lvlSlider.value = (float)level / maxLevel;

        public void SetSmallImprovementBought(bool isBought) => smallImprovementButton.interactable = !isBought;

        public void SetHugeImprovementBought(bool isBought) => hugeImprovementButton.interactable = !isBought;

        public void SetLevelUpAvailable(bool isAvailable) => lvlUpButton.interactable = isAvailable;

        public void SetUnlocked(bool isUnlocked)
        {
            lockPanel.SetActive(!isUnlocked);
            unlockButton.interactable = !isUnlocked;
        }
    }
}
