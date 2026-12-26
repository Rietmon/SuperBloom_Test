using System.Collections.Generic;
using TreasureHunt.Core;

namespace TreasureHunt.Tests
{
    /// <summary>Keeps the save in memory and can pretend that the disk does not work.</summary>
    internal sealed class FakeWalletStorage : IWalletStorage
    {
        public bool IsBroken { get; set; }
        public bool IsCorrupted { get; set; }

        public Dictionary<string, int> Saved { get; private set; } = new Dictionary<string, int>();

        public bool TryLoad(out IReadOnlyDictionary<string, int> balances)
        {
            balances = IsCorrupted ? new Dictionary<string, int>() : Saved;
            return !IsCorrupted;
        }

        public bool TrySave(IReadOnlyDictionary<string, int> balances)
        {
            if (IsBroken) return false;

            Saved = new Dictionary<string, int>(balances);
            return true;
        }
    }
}
