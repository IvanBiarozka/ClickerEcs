using Leopotam.EcsLite;

namespace ClickToEarn.Extensions
{
    public static class EcsPoolExtensions
    {
        /// <summary>
        /// Adds a tag/event component unless the entity already has it, so raising the
        /// same event twice in one frame (double click, two purchases) does not throw.
        /// </summary>
        public static void Raise<T>(this EcsPool<T> pool, int entity) where T : struct
        {
            if (!pool.Has(entity))
                pool.Add(entity);
        }
    }
}
