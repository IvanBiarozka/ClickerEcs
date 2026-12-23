using ClickToEarn.Components;
using ClickToEarn.Data;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Gameplay
{
    /// <summary>Creates one entity per achievement from <see cref="GameConfig.Achievements"/>. Runs before loading the save.</summary>
    public class InitAchievementsSystem : IEcsInitSystem
    {
        private readonly EcsWorldInject _world = default;
        private readonly EcsPoolInject<AchievementComponent> _achievementPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        public void Init(IEcsSystems systems)
        {
            for (int i = 0; i < _config.Value.Achievements.Count; i++)
            {
                int entity = _world.Value.NewEntity();
                _achievementPool.Value.Add(entity).definitionIndex = i;
            }
        }
    }
}
