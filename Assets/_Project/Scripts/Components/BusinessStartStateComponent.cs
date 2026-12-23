namespace ClickToEarn.Components
{
    /// <summary>
    /// The business state as set up in the scene, captured before the save is loaded.
    /// A prestige reset returns the business to it.
    /// </summary>
    public struct BusinessStartStateComponent
    {
        public int level;
        public bool isAvailable;
    }
}
