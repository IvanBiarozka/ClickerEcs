using TMPro;
using UnityEngine;

namespace ClickToEarn.Views
{
    /// <summary>Achievement list panel. The text is built by <see cref="Systems.View.AchievementsViewSystem"/>.</summary>
    public class AchievementsView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI listText;

        public void SetText(string text) => listText.text = text;
    }
}
