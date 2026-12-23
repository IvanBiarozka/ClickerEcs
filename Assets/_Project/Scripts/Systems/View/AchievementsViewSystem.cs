using System.Text;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.View
{
    /// <summary>
    /// Renders the achievement list on the first frame and whenever an achievement is
    /// unlocked (the only frames where it allocates the new string).
    /// </summary>
    public class AchievementsViewSystem : IEcsInitSystem, IEcsRunSystem
    {
        private const string CompletedColor = "#0B5D1E";
        private const string PendingColor = "#3A3A3A";

        private readonly EcsFilterInject<Inc<AchievementComponent>> _achievementFilter = default;
        private readonly EcsFilterInject<Inc<AchievementUnlockedEvent>> _unlockedFilter = default;
        private readonly EcsFilterInject<Inc<AchievementsViewComponent>> _viewFilter = default;
        private readonly EcsPoolInject<AchievementComponent> _achievementPool = default;
        private readonly EcsPoolInject<AchievementsViewComponent> _viewPool = default;
        private readonly EcsCustomInject<GameConfig> _config = default;

        private readonly StringBuilder _builder = new StringBuilder();
        private bool _isDirty;

        public void Init(IEcsSystems systems) => _isDirty = true;

        public void Run(IEcsSystems systems)
        {
            if (!_isDirty && _unlockedFilter.Value.GetEntitiesCount() == 0)
                return;

            _isDirty = false;
            string text = BuildText();
            foreach (int viewEntity in _viewFilter.Value)
            {
                _viewPool.Value.Get(viewEntity).view.SetText(text);
            }
        }

        private string BuildText()
        {
            int completed = 0;
            foreach (int entity in _achievementFilter.Value)
            {
                if (_achievementPool.Value.Get(entity).isCompleted)
                    completed++;
            }

            _builder.Clear();
            _builder.Append("<b>Achievements ").Append(completed).Append('/').Append(_achievementFilter.Value.GetEntitiesCount()).Append("</b>");
            foreach (int entity in _achievementFilter.Value)
            {
                ref AchievementComponent achievement = ref _achievementPool.Value.Get(entity);
                AchievementDefinition definition = _config.Value.Achievements[achievement.definitionIndex];
                _builder.Append('\n')
                    .Append("<color=").Append(achievement.isCompleted ? CompletedColor : PendingColor).Append('>')
                    .Append(achievement.isCompleted ? "[x] " : "[ ] ")
                    .Append(definition.title)
                    .Append("</color>");
            }
            return _builder.ToString();
        }
    }
}
