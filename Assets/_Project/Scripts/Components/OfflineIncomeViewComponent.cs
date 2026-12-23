using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>Link to the "while you were away" popup. Only view systems read it.</summary>
    [Serializable]
    public struct OfflineIncomeViewComponent
    {
        public OfflineIncomeView view;
    }
}
