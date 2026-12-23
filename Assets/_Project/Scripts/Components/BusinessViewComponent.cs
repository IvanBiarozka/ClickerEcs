using ClickToEarn.Views;

namespace ClickToEarn.Components
{
    /// <summary>
    /// Link from a business entity to its UI card, set by <see cref="Systems.Gameplay.SpawnBusinessesSystem"/>.
    /// Only view and input systems read it; gameplay systems work with <see cref="RevenueComponent"/> alone.
    /// </summary>
    public struct BusinessViewComponent
    {
        public BusinessView view;
    }
}
