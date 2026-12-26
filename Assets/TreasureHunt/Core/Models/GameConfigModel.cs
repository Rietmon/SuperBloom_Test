using System.Collections.Generic;

namespace TreasureHunt.Core
{
    /// <summary>Immutable game balance. Knows nothing about where it was loaded from.</summary>
    public sealed class GameConfigModel
    {
        public RoundConfigModel Round { get; }
        public IReadOnlyList<RewardDropModel> RewardDrops { get; }

        public GameConfigModel(RoundConfigModel round, IReadOnlyList<RewardDropModel> rewardDrops)
        {
            Round = round;
            RewardDrops = rewardDrops;
        }
    }

    public sealed class RoundConfigModel
    {
        public int ChestCount { get; }
        public int MaxAttempts { get; }

        /// <summary>Seconds.</summary>
        public float OpenDuration { get; }

        public RoundConfigModel(int chestCount, int maxAttempts, float openDuration)
        {
            ChestCount = chestCount;
            MaxAttempts = maxAttempts;
            OpenDuration = openDuration;
        }
    }

    public sealed class RewardDropModel
    {
        public string RewardId { get; }

        /// <summary>Inclusive.</summary>
        public int MinAmount { get; }

        /// <summary>Inclusive.</summary>
        public int MaxAmount { get; }

        public RewardDropModel(string rewardId, int minAmount, int maxAmount)
        {
            RewardId = rewardId;
            MinAmount = minAmount;
            MaxAmount = maxAmount;
        }
    }
}
