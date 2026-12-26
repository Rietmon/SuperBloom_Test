using System;
using System.Collections.Generic;

namespace TreasureHunt.Core
{
    /// <summary>Owns the balances and saves them on every change.</summary>
    public sealed class WalletController
    {
        public event Action<string, int> BalanceChanged;

        /// <summary>The save could not be understood, so the balances have started from zero.</summary>
        public bool IsSaveCorrupted { get; }

        public IReadOnlyCollection<string> RewardIds => _model.Balances.Keys;

        private readonly IWalletStorage _storage;
        private readonly WalletModel _model;

        public WalletController(IWalletStorage storage)
        {
            _storage = storage;
            IsSaveCorrupted = !storage.TryLoad(out var balances);
            _model = new WalletModel(balances);
        }

        public int GetBalance(string rewardId)
        {
            return _model.Balances.TryGetValue(rewardId, out var balance) ? balance : 0;
        }

        /// <summary>Always adds the reward. Returns false when the new balance could not be saved.</summary>
        public bool Add(Reward reward)
        {
            ApplyReward(reward);
            var isSaved = _storage.TrySave(_model.Balances);
            BalanceChanged?.Invoke(reward.Id, GetBalance(reward.Id));
            return isSaved;
        }

        private void ApplyReward(Reward reward)
        {
            // Stops at the maximum: an overflow would make the balance negative, and such a save is treated as corrupted.
            var balance = (long)GetBalance(reward.Id) + reward.Amount;
            _model.Balances[reward.Id] = (int)Math.Min(balance, int.MaxValue);
        }
    }
}
