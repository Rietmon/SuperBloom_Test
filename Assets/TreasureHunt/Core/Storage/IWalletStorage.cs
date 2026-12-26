using System.Collections.Generic;

namespace TreasureHunt.Core
{
    public interface IWalletStorage
    {
        /// <summary>
        /// Returns false when the save is corrupted, the balances are empty then.
        /// No save at all is fine: it is the first launch.
        /// Throws when the save exists but cannot be read: starting from zero would overwrite a good save.
        /// </summary>
        bool TryLoad(out IReadOnlyDictionary<string, int> balances);

        /// <summary>Returns false when the balances could not be written.</summary>
        bool TrySave(IReadOnlyDictionary<string, int> balances);
    }
}
