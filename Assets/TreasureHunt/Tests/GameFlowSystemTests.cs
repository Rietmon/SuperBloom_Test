using System.Threading;
using NUnit.Framework;
using TreasureHunt.Core;
using TreasureHunt.Game;

namespace TreasureHunt.Tests
{
    /// <summary>The whole game without a scene: real controllers, only the screen, the timer and the disk are fake.</summary>
    public sealed class GameFlowSystemTests
    {
        private const int WinningIndex = 0;

        private ManualDelay _delay;
        private FakeWalletStorage _storage;
        private FakeGameScreen _screen;

        [SetUp]
        public void SetUp()
        {
            _delay = new ManualDelay();
            _storage = new FakeWalletStorage();
            _storage.Saved["coins"] = 5;
            Launch();
        }

        [Test]
        public void Launch_ShowsTheSavedBalance()
        {
            AssertShown("Balance 5 coins", "Menu");
        }

        [Test]
        public void CorruptedSave_IsShownToThePlayer()
        {
            _storage.IsCorrupted = true;

            Launch();

            AssertShown("Menu, save is corrupted");
        }

        [Test]
        public void Win_GivesOneReward_AndShowsIt()
        {
            PlayRound(WinningIndex);

            AssertShown("Balance 15 coins", "Win 10 coins, saved: True", "Chest 0 Winning");
            Assert.AreEqual(15, _storage.Saved["coins"]);
        }

        [Test]
        public void FailedSave_IsShownToThePlayer()
        {
            _storage.IsBroken = true;

            PlayRound(WinningIndex);

            AssertShown("Balance 15 coins", "Win 10 coins, saved: False", "Chest 0 Winning");
        }

        [Test]
        public void Loss_GivesNothing()
        {
            PlayRound(1);

            AssertShown("Loss", "Chest 1 Empty", "Attempts 0/1");
            Assert.AreEqual(5, _storage.Saved["coins"]);
        }

        private void Launch()
        {
            _screen = new FakeGameScreen();

            // "Random" always takes the minimum: chest 0 wins and gives 10 coins.
            var round = new RoundController(
                new RoundConfigModel(3, 1, 2f), _delay.Wait, (min, max) => min, CancellationToken.None);
            var rewards = new RewardController(new[] { new RewardDropModel("coins", 10, 50) }, (min, max) => min);

            new GameFlowSystem(round, rewards, new WalletController(_storage), _screen).Run();
        }

        // Leaves only what was shown after the chest has opened.
        private void PlayRound(int chestIndex)
        {
            _screen.ClickStart();
            _screen.ClickChest(chestIndex);
            _screen.Shown.Clear();
            _delay.Resume(0);
        }

        private void AssertShown(params string[] expected)
        {
            CollectionAssert.AreEqual(expected, _screen.Shown);
        }
    }
}
