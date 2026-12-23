using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>
    /// Link from a business entity to its UI. Only view systems read it;
    /// gameplay systems work with <see cref="RevenueComponent"/> alone.
    /// </summary>
    [Serializable]
    public struct BusinessViewComponent
    {
        public BusinessView view;
    }
}
