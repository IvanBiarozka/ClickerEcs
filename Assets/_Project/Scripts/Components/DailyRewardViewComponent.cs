using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>Link to the daily reward button. Only view and input systems read it.</summary>
    [Serializable]
    public struct DailyRewardViewComponent
    {
        public DailyRewardView view;
    }
}
