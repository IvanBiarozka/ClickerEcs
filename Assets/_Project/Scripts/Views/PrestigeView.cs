using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Prestige panel. <see cref="Render"/> is called every frame (pending points grow with
    /// earnings); texts go through <see cref="CachedText"/>, so unchanged frames cost nothing.
    /// </summary>
    public class PrestigeView : MonoBehaviour
    {
        [field: SerializeField] public Button PrestigeButton { get; private set; }
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private TextMeshProUGUI buttonText;

        private CachedText _info;
        private CachedText _button;

        public void Render(long points, float bonusPercentPerPoint, long pendingPoints)
        {
            _info ??= new CachedText(infoText);
            _button ??= new CachedText(buttonText);

            _info.Begin().Append("Prestige points: ").AppendInt(points)
                .Append("\nRevenue bonus: +").AppendCompact(points * bonusPercentPerPoint).Append('%').Commit();

            _button.Begin();
            if (pendingPoints > 0)
                _button.Append("Reset for\n+").AppendInt(pendingPoints).Append(" points");
            else
                _button.Append("Earn more\nto prestige");
            _button.Commit();

            bool canPrestige = pendingPoints > 0;
            if (PrestigeButton.interactable != canPrestige)
                PrestigeButton.interactable = canPrestige;
        }
    }
}
