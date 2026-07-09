using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    public class BusinessView : MonoBehaviour
    {
        [field: SerializeField] public Button smallImprovementButton { get; private set; }
        [field: SerializeField] public Button hugeImprovementButton { get; private set; }
        [field: SerializeField] public Button unlockButton { get; private set; }
        [SerializeField] private TextMeshProUGUI revenueText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private GameObject lockPanel;

        public void SetLevelText(int level)
        {
            levelText.text = $"Level: {level}";
        }

        public void SetRevenueText(float revenue)
        {
            revenueText.text = $"Revenue:\n {revenue:F1}$";
        }

        public void BuySmallImprovement()
        {
            smallImprovementButton.interactable = false;
        }

        public void BuyHugeImprovement()
        {
            hugeImprovementButton.interactable = false;
        }

        public void UnlockBusiness()
        {
            lockPanel.SetActive(false);
            unlockButton.interactable = false;
        }
    }
}
