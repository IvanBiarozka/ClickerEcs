using System;
using ClickToEarn.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ClickToEarn.Views
{
    /// <summary>
    /// Daily reward button. Rendered every frame; rewrites text only when what it shows
    /// changes (availability, streak, reward amount, or the countdown minute).
    /// </summary>
    public class DailyRewardView : MonoBehaviour
    {
        [field: SerializeField] public Button ClaimButton { get; private set; }
        [SerializeField] private TextMeshProUGUI buttonText;

        private bool _shownAvailable;
        private int _shownStreak = -1;
        private double _shownReward = -1;
        private int _shownMinutesLeft = -1;

        public void Render(bool isAvailable, int streakDay, double reward, TimeSpan untilNext)
        {
            int minutesLeft = isAvailable ? 0 : (int)Math.Ceiling(untilNext.TotalMinutes);
            if (isAvailable == _shownAvailable && streakDay == _shownStreak
                && reward.Equals(_shownReward) && minutesLeft == _shownMinutesLeft)
                return;

            _shownAvailable = isAvailable;
            _shownStreak = streakDay;
            _shownReward = reward;
            _shownMinutesLeft = minutesLeft;

            buttonText.text = isAvailable
                ? $"Daily reward\nDay {streakDay}: +{MoneyFormatter.ToString(reward)}$"
                : $"Next reward in\n{minutesLeft / 60}h {minutesLeft % 60}m";
            ClaimButton.interactable = isAvailable;
        }
    }
}
