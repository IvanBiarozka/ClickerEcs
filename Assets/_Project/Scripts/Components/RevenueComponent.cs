using System;
using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    [Serializable]
    public struct RevenueComponent
    {
        public float revenuePerSecond;
        public BusinessView businessView;
    }
}