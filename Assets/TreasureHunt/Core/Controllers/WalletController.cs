using System;
using System.Collections.Generic;

namespace TreasureHunt.Core
{
    /// <summary>Owns the balances and saves them on every change.</summary>
    public sealed class WalletController
    {
        public event Action<string, int> BalanceChanged;

        public IReadOnlyCollection<string> RewardIds => _model.Balances.Keys;

        private readonly IWalletStorage _storage;
        private readonly WalletModel _model;

        public WalletController(IWalletStorage storage)
        {
            _storage = storage;
            _model = new WalletModel(storage.Load());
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
            // TODO: add the amount to the model.
            throw new NotImplementedException();
        }
    }
}
