using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using TreasureHunt.Core;

namespace TreasureHunt.Tests
{
    public sealed class RoundControllerTests
    {
        private const int WinningIndex = 4;
        private const int MaxAttempts = 2;

        private ManualDelay _delay;
        private CancellationTokenSource _scene;
        private RoundController _round;

        // Everything the round has reported, in order.
        private List<string> _events;

        [SetUp]
        public void SetUp()
        {
            _delay = new ManualDelay();
            _scene = new CancellationTokenSource();
            _events = new List<string>();

            var config = new RoundConfigModel(5, MaxAttempts, 2f);
            _round = new RoundController(config, _delay.Wait, (min, max) => WinningIndex, _scene.Token);
            _round.RoundWon += () => _events.Add("Won");
            _round.RoundLost += () => _events.Add("Lost");
            _round.ChestStateChanged += (index, state) => _events.Add($"{index} {state}");
            _round.AttemptsChanged += attemptsLeft => _events.Add($"Attempts {attemptsLeft}");

            _round.StartRound();
        }

        [TearDown]
        public void TearDown()
        {
            _scene.Dispose();
        }

        [Test]
        public void SelectingAnotherChest_ClosesThePreviousOneAtOnce_AndCostsNoAttempt()
        {
            _round.SelectChest(0);
            _round.SelectChest(1);

            AssertEvents("0 Opening", "0 Closed", "1 Opening");
            Assert.AreEqual(MaxAttempts, _round.AttemptsLeft);
        }

        [Test]
        public void CancelledOpening_NeverResolves([Values] bool timerIgnoresToken)
        {
            _round.SelectChest(WinningIndex);
            _round.SelectChest(1);
            _events.Clear();

            if (timerIgnoresToken) _delay.ResumeIgnoringToken(0);
            else _delay.Resume(0);

            AssertEvents();

            _delay.Resume(1);

            AssertEvents("1 Empty", "Attempts 1");
        }

        [Test]
        public void CancelledChest_CanBeOpenedAgain()
        {
            _round.SelectChest(WinningIndex);
            _round.SelectChest(1);
            _round.SelectChest(WinningIndex);
            _events.Clear();

            // The first two waits were cancelled, only the third one counts.
            for (var i = 0; i < 3; i++) _delay.Resume(i);

            AssertEvents("Won", "4 Winning");
        }

        [Test]
        public void TapOnOpeningOrOpenedChest_IsIgnored()
        {
            Open(0);
            _round.SelectChest(1);
            _events.Clear();

            _round.SelectChest(0);
            _round.SelectChest(1);

            AssertEvents();
            Assert.AreEqual(2, _delay.Count);
        }

        // The outcome goes before the picture: an error on the screen must not cost the player the reward.
        [Test]
        public void WinningChest_EndsTheRound_AndCostsNoAttempt()
        {
            Open(WinningIndex);
            _round.SelectChest(0);

            AssertEvents("4 Opening", "Won", "4 Winning");
            Assert.AreEqual(MaxAttempts, _round.AttemptsLeft);
        }

        [Test]
        public void LastAttempt_LosesTheRound()
        {
            Open(0);
            Open(1);
            _round.SelectChest(WinningIndex);

            AssertEvents("0 Opening", "0 Empty", "Attempts 1", "1 Opening", "Lost", "1 Empty", "Attempts 0");
        }

        [Test]
        public void StartRound_WorksOnlyWhenNoRoundIsPlayed()
        {
            Open(0);
            _round.StartRound();
            Assert.AreEqual(1, _round.AttemptsLeft, "The current round must go on");

            Open(1);
            _round.StartRound();
            Assert.AreEqual(MaxAttempts, _round.AttemptsLeft, "A new round must begin after a loss");

            _events.Clear();
            Open(0);
            AssertEvents("0 Opening", "0 Empty", "Attempts 1");
        }

        [Test]
        public void DestroyedScene_StopsTheOpening_AndIgnoresTaps()
        {
            _round.SelectChest(WinningIndex);
            _events.Clear();

            _scene.Cancel();
            _delay.Resume(0);
            _round.SelectChest(1);

            AssertEvents();
        }

        private void Open(int index)
        {
            _round.SelectChest(index);
            _delay.Resume(_delay.Count - 1);
        }

        private void AssertEvents(params string[] expected)
        {
            CollectionAssert.AreEqual(expected, _events);
        }
    }
}
