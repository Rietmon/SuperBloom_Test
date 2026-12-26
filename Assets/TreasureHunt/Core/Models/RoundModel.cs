using System;

namespace TreasureHunt.Core
{
    // Internal on purpose: systems live in another assembly and cannot reach the model.
    internal sealed class RoundModel
    {
        public RoundPhase Phase { get; set; }
        public ChestState[] Chests { get; set; } = Array.Empty<ChestState>();
        public int WinningIndex { get; set; }
        public int AttemptsLeft { get; set; }
    }
}
