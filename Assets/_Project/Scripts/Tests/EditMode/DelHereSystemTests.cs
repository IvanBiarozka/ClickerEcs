using ClickToEarn.Components;
using ClickToEarn.Events;
using ClickToEarn.Systems.Common;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class DelHereSystemTests : EcsTestBase
    {
        [Test]
        public void Run_RemovesEventButKeepsEntity()
        {
            int business = CreateBusiness(Objects.CreateBusinessData());
            AddEvent<BusinessChangedEvent>(business);
            InitSystems(new DelHereSystem<BusinessChangedEvent>());

            Systems.Run();

            Assert.That(Has<BusinessChangedEvent>(business), Is.False);
            Assert.That(Has<RevenueComponent>(business), Is.True);
        }
    }
}
