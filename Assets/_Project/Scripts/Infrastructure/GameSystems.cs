using ClickToEarn.Events;
using ClickToEarn.Systems.Common;
using ClickToEarn.Systems.Gameplay;
using ClickToEarn.Systems.Input;
using ClickToEarn.Systems.Persistence;
using ClickToEarn.Systems.View;
using Leopotam.EcsLite;

namespace ClickToEarn.Infrastructure
{
    /// <summary>
    /// The game's system pipeline in execution order. Shared by <see cref="EcsGame"/>
    /// and tests, so tests run exactly the production order.
    /// </summary>
    public static class GameSystems
    {
        /// <summary>
        /// Order matters: init (spawn businesses → start state → load → offline income → initial render → input), gameplay, persistence,
        /// view, then one-frame event cleanup. See Docs/ProjectStructure.md.
        /// </summary>
        public static IEcsSystems AddGameSystems(this IEcsSystems systems, SaveGameSystem saveGameSystem)
        {
            return systems
                // Init
                .Add(new SpawnBusinessesSystem())
                .Add(new InitGameStateSystem())
                .Add(new InitAchievementsSystem())
                .Add(new LoadGameSystem())
                .Add(new OfflineIncomeSystem())
                .Add(new InitViewsSystem())
                .Add(new BusinessInputSystem())
                .Add(new PrestigeInputSystem())
                .Add(new DailyRewardInputSystem())
                // Gameplay
                .Add(new RevenueSystem())
                .Add(new UnlockBusinessSystem())
                .Add(new ImproveBusinessSystem())
                .Add(new LevelUpBusinessSystem())
                .Add(new HireManagerSystem())
                .Add(new ManagerSystem())
                .Add(new PrestigeSystem())
                .Add(new DailyRewardSystem())
                .Add(new AchievementSystem())
                // Persistence
                .Add(new AutosaveSystem())
                .Add(saveGameSystem)
                // View
                .Add(new BusinessViewSystem())
                .Add(new MoneyViewSystem())
                .Add(new OfflineIncomeViewSystem())
                .Add(new PrestigeViewSystem())
                .Add(new DailyRewardViewSystem())
                .Add(new AchievementsViewSystem())
                // One-frame cleanup
                .Add(new DelHereSystem<BusinessChangedEvent>())
                .Add(new DelHereSystem<BalanceChangedEvent>())
                .Add(new DelHereSystem<OfflineIncomeEarnedEvent>())
                .Add(new DelHereSystem<AchievementUnlockedEvent>());
        }
    }
}
