using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class MoneyView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _moneyText;

        public void UpdateMoneyText(float money)
        {
            _moneyText.text = $"Money: {money:F1}";
        }
    }
}