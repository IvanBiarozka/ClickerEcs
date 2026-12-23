using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class MoneyView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _moneyText;

        private CachedText _text;

        /// <summary>Called every frame while income flows; allocation-free, see <see cref="CachedText"/>.</summary>
        public void UpdateMoneyText(double money)
        {
            _text ??= new CachedText(_moneyText);
            _text.Begin().Append("Money: ").AppendMoney(money).Append('$').Commit();
        }
    }
}
