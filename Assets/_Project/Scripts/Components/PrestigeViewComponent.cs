using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>Link to the prestige panel. Only view and input systems read it.</summary>
    [Serializable]
    public struct PrestigeViewComponent
    {
        public PrestigeView view;
    }
}
