using ClickToEarn.Economy;
using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class MoneyView : MonoBehaviour
    {
        private const string Prefix = "Money: ";
        private const int BufferSize = 7 + MoneyFormatter.MaxLength + 1;

        [SerializeField] private TextMeshProUGUI _moneyText;

        private readonly char[] _shown = new char[BufferSize];
        private readonly char[] _next = new char[BufferSize];
        private int _shownLength = -1;

        /// <summary>
        /// Called every frame while income flows, so it formats into a reusable buffer
        /// (<see cref="MoneyFormatter.Write"/>) and only pushes text to TMP when the
        /// displayed string actually changes.
        /// </summary>
        public void UpdateMoneyText(double money)
        {
            int length = 0;
            foreach (char c in Prefix)
            {
                _next[length++] = c;
            }
            length = MoneyFormatter.Write(money, _next, length);
            _next[length++] = '$';

            if (IsShown(length))
                return;

            System.Array.Copy(_next, _shown, length);
            _shownLength = length;
            _moneyText.SetCharArray(_shown, 0, length);
        }

        private bool IsShown(int length)
        {
            if (length != _shownLength)
                return false;

            for (int i = 0; i < length; i++)
            {
                if (_next[i] != _shown[i])
                    return false;
            }
            return true;
        }
    }
}
