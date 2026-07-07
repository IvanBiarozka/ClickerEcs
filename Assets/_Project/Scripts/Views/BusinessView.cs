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
        [SerializeField] private GameObject lockPanel;
        public bool TryUnlock {get; private set;}

        private void OnEnable()
        {
            firstImprovementButton.onClick.AddListener(OnButtonClicked);
            secondImprovementButton.onClick.AddListener(OnButtonClicked);
        }

        private void OnDisable()
        {
            firstImprovementButton.onClick.RemoveListener(OnButtonClicked);
            secondImprovementButton.onClick.RemoveListener(OnButtonClicked);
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
    }
}
