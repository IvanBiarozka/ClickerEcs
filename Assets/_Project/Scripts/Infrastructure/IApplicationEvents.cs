using System;

namespace ClickToEarn.Infrastructure
{
    /// <summary>Application lifecycle callbacks for plain C# services.</summary>
    public interface IApplicationEvents
    {
        /// <summary>The app went to background. Mobile OSes may kill it afterwards without OnDestroy.</summary>
        event Action Paused;
    }
}
