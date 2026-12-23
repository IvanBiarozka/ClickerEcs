using ClickToEarn.Components;
using ClickToEarn.Infrastructure;
using ClickToEarn.Systems.Persistence;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace ClickToEarn.Tests.EditMode
{
    /// <summary>
    /// Runs the full production pipeline (<see cref="GameSystems.AddGameSystems"/>) with real
    /// views and checks that a steady-state frame allocates no managed memory. Purchases
    /// (string formatting, JSON save) may allocate; ordinary frames must not.
    /// Runs in the Editor, so frames that rewrite TMP text are excluded (see below).
    /// </summary>
    public class GcAllocationTests : EcsTestBase
    {
        private const int WarmUpFrames = 5;

        [Test]
        public void Frame_WithIncome_DoesNotAllocate()
        {
            int bank = CreateBank(0.55f);
            AttachMoneyView(bank);
            AddPrestige(bank, points: 1);
            AttachPrestigeView();
            World.GetPool<DailyRewardComponent>().Add(bank);
            World.GetPool<DailyRewardViewComponent>().Add(World.NewEntity()).view =
                Objects.CreateDailyRewardView(out _, out _);
            for (int i = 0; i < 3; i++)
            {
                int business = CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 1f + i), isAvailable: i < 2);
                AttachBusinessView(business);
            }
            // Income flows every frame (RevenueSystem → BalanceChangedEvent → MoneyViewSystem → MoneyView),
            // but stays below 0.1 so the label text is not rewritten: TMP_Text.SetText allocates in
            // the Editor only (#if UNITY_EDITOR m_text sync). Label updates are covered in player
            // builds by FrameAllocationMonitor.
            TimeService.DeltaTime = 0.0001f;
            InitPipeline();
            WarmUp();

            Assert.That(() => Systems.Run(), Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void Frame_WithoutAnyChanges_DoesNotAllocate()
        {
            int bank = CreateBank(0f);
            AttachMoneyView(bank);
            int business = CreateBusiness(Objects.CreateBusinessData(), isAvailable: false);
            AttachBusinessView(business);
            InitPipeline();
            WarmUp();

            Assert.That(() => Systems.Run(), Is.Not.AllocatingGCMemory());
        }

        private void InitPipeline()
        {
            InitSystems(systems => systems.AddGameSystems(new SaveGameSystem()));
        }

        /// <summary>First frames render the initial state and grow ECS pools and TMP buffers.</summary>
        private void WarmUp()
        {
            for (int i = 0; i < WarmUpFrames; i++)
            {
                Systems.Run();
            }
        }
    }
}
