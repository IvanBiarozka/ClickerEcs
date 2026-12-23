using ClickToEarn.Data;
using UnityEngine;

namespace ClickToEarn.Views
{
    /// <summary>Instantiates the business card prefab under the scrollable business list.</summary>
    public sealed class BusinessViewFactory : IBusinessViewFactory
    {
        private readonly BusinessView _prefab;
        private readonly Transform _container;

        public BusinessViewFactory(BusinessView prefab, Transform container)
        {
            _prefab = prefab;
            _container = container;
        }

        public BusinessView Create(BusinessDataContainer config)
        {
            BusinessView view = Object.Instantiate(_prefab, _container);
            view.name = $"Business ({config.name})";
            return view;
        }
    }
}
