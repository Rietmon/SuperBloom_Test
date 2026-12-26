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
            // TODO: random reward type.
            throw new NotImplementedException();
        }

        private int RollAmount(RewardDropModel drop)
        {
            // TODO: random amount, both bounds inclusive.
            throw new NotImplementedException();
        }
    }
}
