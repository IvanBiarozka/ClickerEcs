using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class MoneyView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _moneyText;

        private long _displayedTenths = long.MinValue;

        /// <summary>
        /// Called every frame by RevenueSystem, so it only touches the text when the
        /// displayed value (one decimal place) changes, and formats via TMP's
        /// non-allocating <see cref="TMP_Text.SetText(string, float)"/>.
        /// </summary>
        public void UpdateMoneyText(float money)
        {
            long tenths = (long)System.Math.Floor(money * 10.0);
            if (tenths == _displayedTenths)
                return;

            _displayedTenths = tenths;
            _moneyText.SetText("Money: {0:1}", tenths / 10f);
        }
    }
}
