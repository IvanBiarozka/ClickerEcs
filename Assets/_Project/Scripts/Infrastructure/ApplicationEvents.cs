using System;
using UnityEngine;

namespace ClickToEarn.Infrastructure
{
    /// <summary>
    /// Forwards Unity lifecycle messages as C# events, so <see cref="EcsGame"/>
    /// does not need to be a MonoBehaviour. Created by <see cref="GameLifetimeScope"/>.
    /// </summary>
    public sealed class ApplicationEvents : MonoBehaviour, IApplicationEvents
    {
        public event Action Paused;

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                Paused?.Invoke();
        }
    }
}
