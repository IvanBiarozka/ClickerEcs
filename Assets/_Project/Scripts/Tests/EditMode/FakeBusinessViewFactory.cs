using System.Collections.Generic;
using ClickToEarn.Data;
using ClickToEarn.Views;

namespace ClickToEarn.Tests.EditMode
{
    public sealed class FakeBusinessViewFactory : IBusinessViewFactory
    {
        private readonly TestObjects _objects;

        public readonly List<BusinessDataContainer> Requested = new List<BusinessDataContainer>();

        public FakeBusinessViewFactory(TestObjects objects) => _objects = objects;

        public BusinessView Create(BusinessDataContainer config)
        {
            Requested.Add(config);
            return _objects.CreateBusinessView().View;
        }
    }
}
