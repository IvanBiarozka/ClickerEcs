using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>Link from the bank entity to the money label. Only view systems read it.</summary>
    [Serializable]
    public struct MoneyViewComponent
    {
        public MoneyView view;
    }
}
