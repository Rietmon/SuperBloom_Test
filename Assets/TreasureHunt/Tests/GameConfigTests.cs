using System.Collections.Generic;
using NUnit.Framework;
using TreasureHunt.Core;

namespace TreasureHunt.Tests
{
    public sealed class GameConfigTests
    {
        private static IReadOnlyList<string> Validate(
            int chestCount, int maxAttempts, float openDuration, params RewardDropModel[] drops)
        {
            var round = new RoundConfigModel(chestCount, maxAttempts, openDuration);
            return GameConfigValidator.Validate(new GameConfigModel(round, drops));
        }

        [TestCase(1, 1, 0f)]
        [TestCase(9, 3, 2f)]
        [TestCase(100, 100, 3600f)]
        public void ValidRound_IsAccepted(int chestCount, int maxAttempts, float openDuration)
        {
            CollectionAssert.IsEmpty(Validate(chestCount, maxAttempts, openDuration, new RewardDropModel("coins", 1, 1)));
        }

        [TestCase(0, 3, 2f)]
        [TestCase(101, 3, 2f)]
        [TestCase(9, 0, 2f)]
        [TestCase(9, 3, -1f)]
        [TestCase(9, 3, float.NaN)]
        public void InvalidRound_IsRejected(int chestCount, int maxAttempts, float openDuration)
        {
            Assert.AreEqual(1, Validate(chestCount, maxAttempts, openDuration, new RewardDropModel("coins", 1, 1)).Count);
        }

        [TestCase(0, 5)]
        [TestCase(5, 4)]
        public void InvalidRewardAmount_IsRejected(int minAmount, int maxAmount)
        {
            Assert.AreEqual(1, Validate(9, 3, 2f, new RewardDropModel("coins", minAmount, maxAmount)).Count);
        }

        [Test]
        public void MissingOrRepeatedRewards_AreRejected()
        {
            var coins = new RewardDropModel("coins", 1, 1);

            Assert.AreEqual(1, Validate(9, 3, 2f).Count);
            Assert.AreEqual(1, Validate(9, 3, 2f, coins, coins).Count);
        }
    }
}
