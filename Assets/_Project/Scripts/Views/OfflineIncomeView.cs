using System;
using ClickToEarn.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// "While you were away" popup. Closing it is pure UI (no game state), so the
    /// view handles its own close button.
    /// </summary>
    public class OfflineIncomeView : MonoBehaviour
    {
        [SerializeField] private GameObject window;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button closeButton;

        public bool IsShown => window.activeSelf;

        private void Awake() => closeButton.onClick.AddListener(Hide);

        private void OnDestroy() => closeButton.onClick.RemoveListener(Hide);

        public void Show(double amount, double seconds)
        {
            messageText.text = $"While you were away ({FormatDuration(seconds)})\nyou earned {MoneyFormatter.ToString(amount)}$";
            window.SetActive(true);
        }

        public void Hide() => window.SetActive(false);

        public static string FormatDuration(double seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(Math.Max(0, seconds));
            if (time.TotalHours >= 1)
                return $"{(int)time.TotalHours}h {time.Minutes}m";
            if (time.TotalMinutes >= 1)
                return $"{time.Minutes}m {time.Seconds}s";
            return $"{time.Seconds}s";
        }
    }
}
