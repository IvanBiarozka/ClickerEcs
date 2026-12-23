using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Extensions;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Input
{
    /// <summary>Turns the daily reward button click into <see cref="ClaimDailyRewardEvent"/> on the bank.</summary>
    public class DailyRewardInputSystem : IEcsInitSystem, IEcsDestroySystem
    {
        private readonly EcsFilterInject<Inc<DailyRewardViewComponent>> _viewFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<DailyRewardViewComponent> _viewPool = default;
        private readonly EcsPoolInject<ClaimDailyRewardEvent> _claimPool = default;

        public void Init(IEcsSystems systems)
        {
            foreach (int viewEntity in _viewFilter.Value)
            {
                _viewPool.Value.Get(viewEntity).view.ClaimButton.onClick.AddListener(RequestClaim);
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            foreach (int viewEntity in _viewFilter.Value)
            {
                _viewPool.Value.Get(viewEntity).view.ClaimButton.onClick.RemoveListener(RequestClaim);
            }
        }

        private void RequestClaim()
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                _claimPool.Value.Raise(bankEntity);
            }
        }
    }
}
