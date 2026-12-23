using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>Link to the achievements panel. Only view systems read it.</summary>
    [Serializable]
    public struct AchievementsViewComponent
    {
        public AchievementsView view;
    }
}
