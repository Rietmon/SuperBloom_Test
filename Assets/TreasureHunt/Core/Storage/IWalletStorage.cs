using System.Collections.Generic;

namespace TreasureHunt.Core
{
    public interface IWalletStorage
    {
        /// <summary>
        /// Returns an empty dictionary when nothing has been saved yet or the save is corrupted.
        /// Throws when the save exists but cannot be read: starting from zero would overwrite a good save.
        /// </summary>
        IReadOnlyDictionary<string, int> Load();

        /// <summary>Returns false when the balances could not be written.</summary>
        bool TrySave(IReadOnlyDictionary<string, int> balances);
    }
}
