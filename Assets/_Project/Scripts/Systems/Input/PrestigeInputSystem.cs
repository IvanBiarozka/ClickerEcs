using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Input
{
    /// <summary>Turns the prestige button click into <see cref="PrestigeEvent"/> on the bank.</summary>
    public class PrestigeInputSystem : IEcsInitSystem, IEcsDestroySystem
    {
        private readonly EcsFilterInject<Inc<PrestigeViewComponent>> _viewFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<PrestigeViewComponent> _viewPool = default;
        private readonly EcsPoolInject<PrestigeEvent> _prestigePool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int viewEntity in _viewFilter.Value)
            {
                _viewPool.Value.Get(viewEntity).view.PrestigeButton.onClick.AddListener(RequestPrestige);
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            foreach (int viewEntity in _viewFilter.Value)
            {
                _viewPool.Value.Get(viewEntity).view.PrestigeButton.onClick.RemoveListener(RequestPrestige);
            }
        }

        private void RequestPrestige()
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                _prestigePool.Value.Raise(bankEntity);
            }
        }
    }
}
