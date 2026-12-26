using System.Collections.Generic;
using System.Linq;

namespace TreasureHunt.Core
{
    /// <summary>Checks a config from any source before the game starts.</summary>
    public static class GameConfigValidator
    {
        private const int MaxChestCount = 100;
        private const float MaxOpenDuration = 3600f;

        private const int MaxRewardAmount = 1_000_000;

        /// <summary>Returns a list of problems, empty when the config is valid.</summary>
        public static IReadOnlyList<string> Validate(GameConfigModel config)
        {
            var errors = new List<string>();
            CheckRound(config.Round, errors);
            CheckRewardDrops(config.RewardDrops, errors);
            return errors;
        }

        private static void CheckRound(RoundConfigModel round, List<string> errors)
        {
            if (round.ChestCount < 1 || round.ChestCount > MaxChestCount)
            {
                errors.Add($"Chest count must be from 1 to {MaxChestCount}, got {round.ChestCount}");
            }

            if (round.MaxAttempts < 1) errors.Add($"Max attempts must be at least 1, got {round.MaxAttempts}");

            // Written as "not inside the range", because every comparison with NaN is false.
            if (!(round.OpenDuration >= 0f && round.OpenDuration <= MaxOpenDuration))
            {
                errors.Add($"Open duration must be from 0 to {MaxOpenDuration} seconds, got {round.OpenDuration}");
            }
        }

        private static void CheckRewardDrops(IReadOnlyList<RewardDropModel> drops, List<string> errors)
        {
            if (drops.Count == 0) errors.Add("There are no reward drops");

            foreach (var drop in drops)
            {
                if (drop.MinAmount < 1 || drop.MinAmount > drop.MaxAmount || drop.MaxAmount > MaxRewardAmount)
                {
                    errors.Add($"Reward '{drop.RewardId}' must have 1 <= min <= max <= {MaxRewardAmount}, got {drop.MinAmount}..{drop.MaxAmount}");
                }
            }

            foreach (var group in drops.GroupBy(drop => drop.RewardId).Where(group => group.Count() > 1))
            {
                errors.Add($"Reward '{group.Key}' is listed {group.Count()} times");
            }
        }
    }
}
