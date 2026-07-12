using System;
using ClickToEarn.Components;
using ClickToEarn.Services.Save;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems
{
    /// <summary>
    /// Runs once at startup, before <see cref="InitBusinessSystem"/>. Reads the
    /// save file and restores the outstanding RevenueComponent fields, the bank
    /// balance, and the last-save timestamp. If no save exists, does nothing
    /// (fresh game).
    ///
    /// Businesses are matched by scene index order: the iteration order of the
    /// RevenueComponent filter is the same order the save was written in.
    /// </summary>
    public class LoadGameSystem : IEcsInitSystem
    {
        private readonly EcsFilterInject<Inc<RevenueComponent>> _revenueFilter = default;
        private readonly EcsFilterInject<Inc<BankComponent>> _bankFilter = default;
        private readonly EcsPoolInject<RevenueComponent> _revenuePool = default;
        private readonly EcsPoolInject<BankComponent> _bankPool = default;
        private readonly EcsPoolInject<LastSaveTimeComponent> _lastSaveTimePool = default;
        private readonly EcsCustomInject<SaveService> _saveService = default;

        public void Init(IEcsSystems systems)
        {
            GameSaveData save = _saveService.Value.Load();
            if (save == null)
                return;

            int index = 0;
            foreach (int entity in _revenueFilter.Value)
            {
                if (index >= save.businesses.Length)
                    break;
                
                BusinessSaveData data = save.businesses[index++];
                ref RevenueComponent revenue = ref _revenuePool.Value.Get(entity);
                revenue.level = Math.Max(1, data.level);
                revenue.level = Math.Min(revenue.level, revenue.businessDataContainer.MaxLevel);
                revenue.isAvailable = data.isAvailable;
                revenue.isSmallImproved = data.isSmallImproved;
                revenue.isHugeImproved = data.isHugeImproved;
            }

            foreach (int bankEntity in _bankFilter.Value)
            {
                ref BankComponent bank = ref _bankPool.Value.Get(bankEntity);
                bank.bankBalance = save.bankBalance;
                if (bank.moneyView != null)
                {
                    bank.moneyView.UpdateMoneyText(bank.bankBalance);
                }

                ref LastSaveTimeComponent last = ref _lastSaveTimePool.Value.Add(bankEntity);
                last.ticks = TryParseTicks(save.lastSaveTimeUtc);
            }
        }

        private static long TryParseTicks(string isoUtc)
        {
            if (string.IsNullOrEmpty(isoUtc))
            {
                return 0;
            }

            return DateTime.TryParse(isoUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime dt)
                ? dt.ToUniversalTime().Ticks
                : 0;
        }
    }
}
