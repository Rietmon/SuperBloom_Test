using System.Collections.Generic;

namespace TreasureHunt.Core
{
    internal sealed class WalletModel
    {
        /// <summary>Amount by reward id.</summary>
        public Dictionary<string, int> Balances { get; }

        public WalletModel(IReadOnlyDictionary<string, int> balances)
        {
            Balances = new Dictionary<string, int>(balances);
        }
    }
}
