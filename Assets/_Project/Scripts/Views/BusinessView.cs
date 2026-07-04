using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    public class BusinessView : MonoBehaviour
    {
        [field: SerializeField] public Button firstImprovementButton { get; private set; }
        [field: SerializeField] public Button secondImprovementButton { get; private set; }
        [field: SerializeField] public Button unlockButton { get; private set; }
        [SerializeField] private TextMeshProUGUI revenueText;
        [SerializeField] private MoneyView moneyView;
        [SerializeField] private GameObject lockPanel;

        private void OnEnable()
        {
            firstImprovementButton.onClick.AddListener(OnButtonClicked);
            secondImprovementButton.onClick.AddListener(OnButtonClicked);
            unlockButton.onClick.AddListener(UnlockBusiness);
        }

        private void OnDisable()
        {
            firstImprovementButton.onClick.RemoveListener(OnButtonClicked);
            secondImprovementButton.onClick.RemoveListener(OnButtonClicked);
            unlockButton.onClick.RemoveListener(UnlockBusiness);
        }

        private void OnButtonClicked()
        {
            Debug.Log("Button clicked!");
        }

        public void UnlockBusiness()
        {
            lockPanel.SetActive(false);
            unlockButton.interactable = false;
        }

        public void UpdateRevenueText(float revenuePerSecond)
        {
            moneyView.UpdateMoneyText(revenuePerSecond * Time.deltaTime);
        }
    }
}
