using System.Collections.Generic;
using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Systems.Gameplay;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class SpawnBusinessesSystemTests : EcsTestBase
    {
        private List<int> BusinessEntities()
        {
            List<int> entities = new List<int>();
            foreach (int entity in World.Filter<RevenueComponent>().End())
            {
                entities.Add(entity);
            }
            return entities;
        }

        [Test]
        public void Init_CreatesBusinessPerConfigInOrder()
        {
            BusinessDataContainer first = Objects.CreateBusinessData(displayName: "First", isUnlockedAtStart: true);
            BusinessDataContainer second = Objects.CreateBusinessData(displayName: "Second");
            TestObjects.SetBusinesses(Config, first, second);

            InitSystems(new SpawnBusinessesSystem());

            List<int> entities = BusinessEntities();
            Assert.That(entities.Count, Is.EqualTo(2));
            ref RevenueComponent a = ref Get<RevenueComponent>(entities[0]);
            ref RevenueComponent b = ref Get<RevenueComponent>(entities[1]);
            Assert.That(a.businessDataContainer, Is.SameAs(first));
            Assert.That(a.level, Is.EqualTo(1));
            Assert.That(a.isAvailable, Is.True);
            Assert.That(b.businessDataContainer, Is.SameAs(second));
            Assert.That(b.isAvailable, Is.False);
        }

        [Test]
        public void Init_WithFactory_CreatesCardForEachBusiness()
        {
            BusinessDataContainer first = Objects.CreateBusinessData();
            BusinessDataContainer second = Objects.CreateBusinessData();
            TestObjects.SetBusinesses(Config, first, second);
            FakeBusinessViewFactory factory = new FakeBusinessViewFactory(Objects);
            ViewFactory = factory;

            InitSystems(new SpawnBusinessesSystem());

            Assert.That(factory.Requested, Is.EqualTo(new[] { first, second }));
            foreach (int entity in BusinessEntities())
            {
                Assert.That(Get<BusinessViewComponent>(entity).view, Is.Not.Null);
            }
        }

        [Test]
        public void Init_WithoutFactory_CreatesEntitiesOnly()
        {
            TestObjects.SetBusinesses(Config, Objects.CreateBusinessData());

            InitSystems(new SpawnBusinessesSystem());

            Assert.That(BusinessEntities().Count, Is.EqualTo(1));
            Assert.That(World.Filter<BusinessViewComponent>().End().GetEntitiesCount(), Is.EqualTo(0));
        }
    }
}
