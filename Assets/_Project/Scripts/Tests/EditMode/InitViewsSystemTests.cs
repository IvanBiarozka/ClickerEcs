using ClickToEarn.Events;
using ClickToEarn.Systems.View;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class InitViewsSystemTests : EcsTestBase
    {
        [Test]
        public void Init_MarksEveryBusinessAndBankChanged()
        {
            int bank = CreateBank(0f);
            int first = CreateBusiness(Objects.CreateBusinessData());
            int second = CreateBusiness(Objects.CreateBusinessData(), isAvailable: false);

            InitSystems(new InitViewsSystem());

            Assert.That(Has<BusinessChangedEvent>(first), Is.True);
            Assert.That(Has<BusinessChangedEvent>(second), Is.True);
            Assert.That(Has<BalanceChangedEvent>(bank), Is.True);
        }
    }
}
