using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Prestige panel. <see cref="Render"/> is called every frame (pending points grow with
    /// earnings) and only rewrites text when the numbers change.
    /// </summary>
    public class PrestigeView : MonoBehaviour
    {
        [field: SerializeField] public Button PrestigeButton { get; private set; }
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private TextMeshProUGUI buttonText;

        private long _shownPoints = -1;
        private long _shownPending = -1;

        public void Render(long points, float bonusPercentPerPoint, long pendingPoints)
        {
            if (points == _shownPoints && pendingPoints == _shownPending)
                return;

            _shownPoints = points;
            _shownPending = pendingPoints;
            infoText.text = $"Prestige points: {points}\nRevenue bonus: +{points * bonusPercentPerPoint:0.#}%";
            buttonText.text = pendingPoints > 0 ? $"Reset for\n+{pendingPoints} points" : "Earn more\nto prestige";
            PrestigeButton.interactable = pendingPoints > 0;
        }
    }
}
