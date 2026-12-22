using ClickToEarn.Components;
using ClickToEarn.Systems;
using NUnit.Framework;
using UnityEngine;

namespace ClickToEarn.Tests.EditMode
{
    public class RevenueSystemTests : EcsTestBase
    {
        [Test]
        public void Init_UnlockedBusiness_HidesLockPanel()
        {
            CreateBank(0f);
            TestBusinessView view = Objects.CreateBusinessView();
            CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, view: view);

            InitSystems(new RevenueSystem());

            Assert.That(view.LockPanel.activeSelf, Is.False);
        }

        [Test]
        public void Run_SumsRevenueOfUnlockedBusinessesOnly()
        {
            int bank = CreateBank(0f);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 2f), isAvailable: true, level: 3);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 5f), isAvailable: true, level: 1);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 100f), isAvailable: false);
            InitSystems(new RevenueSystem());

            Systems.Run();

            // Time.deltaTime is engine-driven; the system must credit exactly (6 + 5) per second of it.
            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(11f * Time.deltaTime).Within(1e-4f));
        }

        [Test]
        public void Run_NoUnlockedBusinesses_BalanceUnchanged()
        {
            int bank = CreateBank(42f);
            CreateBusiness(Objects.CreateBusinessData(revenuePerSecond: 100f), isAvailable: false);
            InitSystems(new RevenueSystem());

            Systems.Run();

            Assert.That(Get<BankComponent>(bank).bankBalance, Is.EqualTo(42f));
        }
    }
}
