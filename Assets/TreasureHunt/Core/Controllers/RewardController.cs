using System;
using System.Collections.Generic;

namespace TreasureHunt.Core
{
    /// <summary>Decides what a win gives. Does not know who wins or where the reward goes.</summary>
    public sealed class RewardController
    {
        private readonly IReadOnlyList<RewardDropModel> _drops;
        private readonly Func<int, int, int> _randomRange;

        /// <param name="randomRange">Random integer in [min, max).</param>
        public RewardController(IReadOnlyList<RewardDropModel> drops, Func<int, int, int> randomRange)
        {
            _drops = drops;
            _randomRange = randomRange;
        }

        public Reward Roll()
        {
            var drop = PickDrop();
            return new Reward(drop.RewardId, RollAmount(drop));
        }

        private RewardDropModel PickDrop()
        {
            return _drops[_randomRange(0, _drops.Count)];
        }

        private int RollAmount(RewardDropModel drop)
        {
            // The upper bound of the range is exclusive.
            return _randomRange(drop.MinAmount, drop.MaxAmount + 1);
        }
    }
}
