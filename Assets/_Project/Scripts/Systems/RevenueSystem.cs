using ClickToEarn.Components;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace ClickToEarn.Systems
{
    public class RevenueSystem : IEcsInitSystem, IEcsRunSystem
    {
        /// <summary>
        /// Manual injection
        /// </summary>
        //private readonly EcsWorld _world = null;
        //private EcsFilter _filter = null;
        //private EcsPool<RevenueComponent> _revenuePool = null;

        /// <summary>
        /// Auto-injection with UniLeo
        /// </summary>
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        
        public void Init(IEcsSystems systems)
        {
            foreach (int revenueEntity in _revenueFilter.Value)
            {
                ref RevenueComponent revenueComponent = ref _revenuePool.Value.Get(revenueEntity);
                if (revenueComponent.isAvailable)
                {
                    revenueComponent.businessView.UnlockBusiness();
                }
            }
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bankComponent = ref _bankPool.Value.Get(bankEntity);
                float revenuePerSecond = 0f;
                foreach (int entity in _revenueFilter.Value)
                {
                    ref RevenueComponent revenueComponent = ref _revenuePool.Value.Get(entity);
                    if (revenueComponent.isAvailable)
                    {
                        revenuePerSecond += revenueComponent.TotalRevenuePerSecond;
                    }
                }

                if (revenuePerSecond > 0f)
                {
                    bankComponent.bankBalance += revenuePerSecond * Time.deltaTime;
                    bankComponent.moneyView.UpdateMoneyText(bankComponent.bankBalance);
                }
            }   
        }
    }
}