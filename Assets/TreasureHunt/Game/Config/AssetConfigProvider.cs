using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Core;

namespace TreasureHunt.Game
{
    /// <summary>Turns the config asset into a plain model, so nothing below this class sees a ScriptableObject.</summary>
    public sealed class AssetConfigProvider : IConfigProvider
    {
        private readonly GameConfigAsset _asset;

        public AssetConfigProvider(GameConfigAsset asset)
        {
            _asset = asset;
        }

        // An empty reference exists only in an asset, so it is checked here and not in the validator.
        private static RewardDropModel CreateRewardDrop(GameConfigAsset.RewardDrop drop, int index)
        {
            if (drop.Reward == null)
            {
                throw new InvalidOperationException($"Game config: Reward Drops, Element {index} has no reward assigned");
            }

            return new RewardDropModel(drop.Reward.Id, drop.MinAmount, drop.MaxAmount);
        }

        public UniTask<GameConfigModel> LoadAsync(CancellationToken cancellationToken)
        {
            var round = new RoundConfigModel(_asset.ChestCount, _asset.MaxAttempts, _asset.OpenDuration);
            var rewardDrops = _asset.RewardDrops.Select(CreateRewardDrop).ToList();

            return UniTask.FromResult(new GameConfigModel(round, rewardDrops));
        }
    }
}
