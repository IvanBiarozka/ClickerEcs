using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Systems.Persistence;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class AutosaveSystemTests : EcsTestBase
    {
        [Test]
        public void Run_IntervalElapsed_RaisesSaveOnBank()
        {
            int bank = CreateBank(0);
            TestObjects.SetConfigValue(Config, nameof(GameConfig.AutosaveIntervalSeconds), 30f);
            TimeService.DeltaTime = 10f;
            InitSystems(new AutosaveSystem());

            Systems.Run();
            Systems.Run();
            Assert.That(Has<SaveGameEvent>(bank), Is.False);

            Systems.Run();
            Assert.That(Has<SaveGameEvent>(bank), Is.True);
        }

        [Test]
        public void Run_AfterSave_StartsNewInterval()
        {
            int bank = CreateBank(0);
            TestObjects.SetConfigValue(Config, nameof(GameConfig.AutosaveIntervalSeconds), 30f);
            TimeService.DeltaTime = 30f;
            InitSystems(new AutosaveSystem());
            Systems.Run();
            World.GetPool<SaveGameEvent>().Del(bank);

            TimeService.DeltaTime = 20f;
            Systems.Run();

            Assert.That(Has<SaveGameEvent>(bank), Is.False);
        }
    }
}
