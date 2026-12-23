using ClickToEarn.Data;

namespace ClickToEarn.Views
{
    /// <summary>Creates the UI card of a business. Injected into ECS; absent in gameplay tests.</summary>
    public interface IBusinessViewFactory
    {
        BusinessView Create(BusinessDataContainer config);
    }
}
