using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace ClickToEarn.Systems.Common
{
    /// <summary>
    /// Removes one-frame event <typeparamref name="T"/> from every entity. Register it
    /// after the last system that reads the event.
    /// </summary>
    public class DelHereSystem<T> : IEcsRunSystem where T : struct
    {
        private readonly EcsFilterInject<Inc<T>> _filter = default;
        private readonly EcsPoolInject<T> _pool = default;

        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter.Value)
            {
                _pool.Value.Del(entity);
            }
        }
    }
}
