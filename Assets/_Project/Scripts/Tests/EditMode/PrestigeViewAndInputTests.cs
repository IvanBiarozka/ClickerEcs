using ClickToEarn.Components;
using ClickToEarn.Data;
using ClickToEarn.Events;
using ClickToEarn.Systems.Gameplay;
using ClickToEarn.Systems.Input;
using ClickToEarn.Systems.View;
using NUnit.Framework;

namespace ClickToEarn.Tests.EditMode
{
    public class PrestigeViewAndInputTests : EcsTestBase
    {
        [Test]
        public void ViewSystem_ShowsPointsBonusAndPending()
        {
            TestObjects.SetConfigValue(Config, nameof(GameConfig.PrestigeEarningsPerPoint), 1000f);
            TestObjects.SetConfigValue(Config, nameof(GameConfig.PrestigeBonusPercentPerPoint), 10f);
            int bank = CreateBank(0);
            Get<BankComponent>(bank).earnedSinceReset = 4000;
            AddPrestige(bank, points: 3);
            TestPrestigeView view = AttachPrestigeView();
            InitSystems(new PrestigeViewSystem());

            Systems.Run();

            Assert.That(view.InfoText.text, Does.Contain("Prestige points: 3"));
            Assert.That(view.InfoText.text, Does.Contain("+30%"));
            Assert.That(view.ButtonText.text, Does.Contain("+2 points"));
            Assert.That(view.Button.interactable, Is.True);
        }

        [Test]
        public void ViewSystem_NothingToGain_DisablesButton()
        {
            int bank = CreateBank(0);
            AddPrestige(bank);
            TestPrestigeView view = AttachPrestigeView();
            InitSystems(new PrestigeViewSystem());

            Systems.Run();

            Assert.That(view.Button.interactable, Is.False);
        }

        [Test]
        public void InputSystem_Click_RaisesPrestigeOnBank()
        {
            int bank = CreateBank(0);
            TestPrestigeView view = AttachPrestigeView();
            InitSystems(new PrestigeInputSystem());

            view.Button.onClick.Invoke();

            Assert.That(Has<PrestigeEvent>(bank), Is.True);
        }

        [Test]
        public void InitGameStateSystem_CapturesSceneStateAndAddsPrestige()
        {
            int bank = CreateBank(0);
            int business = CreateBusiness(Objects.CreateBusinessData(), isAvailable: true, level: 3);

            InitSystems(new InitGameStateSystem());

            Assert.That(Has<PrestigeComponent>(bank), Is.True);
            ref BusinessStartStateComponent start = ref Get<BusinessStartStateComponent>(business);
            Assert.That(start.level, Is.EqualTo(3));
            Assert.That(start.isAvailable, Is.True);
        }
    }
}
