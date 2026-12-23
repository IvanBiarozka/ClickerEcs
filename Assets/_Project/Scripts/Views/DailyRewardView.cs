using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Daily reward button. Rendered every frame — the reward follows current revenue, which a
    /// manager can raise every frame — so the text goes through <see cref="CachedText"/>.
    /// </summary>
    public class DailyRewardView : MonoBehaviour
    {
        [field: SerializeField] public Button ClaimButton { get; private set; }
        [SerializeField] private TextMeshProUGUI buttonText;

        private CachedText _text;

        public void Render(bool isAvailable, int streakDay, double reward, TimeSpan untilNext)
        {
            _text ??= new CachedText(buttonText);
            _text.Begin();
            if (isAvailable)
            {
                _text.Append("Daily reward\nDay ").AppendInt(streakDay).Append(": +").AppendMoney(reward).Append('$');
            }
            else
            {
                int minutesLeft = (int)Math.Ceiling(untilNext.TotalMinutes);
                _text.Append("Next reward in\n").AppendInt(minutesLeft / 60).Append("h ").AppendInt(minutesLeft % 60).Append('m');
            }
            _text.Commit();

            if (ClaimButton.interactable != isAvailable)
                ClaimButton.interactable = isAvailable;
        }
    }
}
