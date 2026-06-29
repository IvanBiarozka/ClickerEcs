using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class MoneyView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _moneyText;

        private float _currentMoney = 0f;

        public void UpdateMoneyText(float money)
        {
            _currentMoney += money;
            _moneyText.text = $"Money: {_currentMoney:F1}";
        }
    }
}