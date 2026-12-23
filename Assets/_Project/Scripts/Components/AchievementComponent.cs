namespace ClickToEarn.Components
{
    /// <summary>
    /// One entity per achievement, created by <see cref="Systems.Gameplay.InitAchievementsSystem"/>.
    /// <see cref="definitionIndex"/> points into <see cref="Data.GameConfig.Achievements"/>.
    /// </summary>
    public struct AchievementComponent
    {
        public int definitionIndex;
        public bool isCompleted;
    }
}
