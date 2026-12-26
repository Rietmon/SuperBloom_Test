using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Core;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace TreasureHunt.Game
{
    /// <summary>The only place that knows all the layers: checks the data, creates controllers, connects systems.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const string WalletFileName = "wallet.json";

        [SerializeField] private GameConfigAsset _config;
        [SerializeField] private RewardCatalogAsset _rewardCatalog;

        [SerializeField] private GameScreenView _screen;

        private static UniTask Delay(float seconds, CancellationToken cancellationToken)
        {
            return UniTask.Delay(TimeSpan.FromSeconds(seconds), cancellationToken: cancellationToken);
        }

        private static void RequireAssigned(Object reference, string fieldName)
        {
            if (reference == null)
            {
                throw new InvalidOperationException($"{nameof(GameBootstrap)}: {fieldName} is not assigned in the Inspector");
            }
        }

        private static void ThrowIfAny(string source, IEnumerable<string> errors)
        {
            var list = errors.ToList();
            if (list.Count > 0) throw new InvalidOperationException($"Invalid {source}: {string.Join("; ", list)}");
        }

        private void Start()
        {
            BootAsync(destroyCancellationToken).Forget();
        }

        private async UniTaskVoid BootAsync(CancellationToken sceneToken)
        {
            // Outside of the try: without the screen there is nowhere to show the error.
            RequireAssigned(_screen, "Screen");

            try
            {
                _screen.ShowBootStatus(BootStatus.Loading);

                var config = await LoadValidConfigAsync(sceneToken);
                StartGame(config, sceneToken);
            }
            catch (Exception exception) when (!sceneToken.IsCancellationRequested)
            {
                Debug.LogException(exception);
                _screen.ShowBootStatus(BootStatus.Failed);
            }
        }

        private async UniTask<GameConfigModel> LoadValidConfigAsync(CancellationToken sceneToken)
        {
            RequireAssigned(_config, "Config");
            RequireAssigned(_rewardCatalog, "Reward Catalog");
            ThrowIfAny("reward catalog", _rewardCatalog.FindErrors());

            IConfigProvider provider = new AssetConfigProvider(_config);
            var config = await provider.LoadAsync(sceneToken);
            sceneToken.ThrowIfCancellationRequested();

            ThrowIfAny("game config", GameConfigValidator.Validate(config).Concat(FindUnknownRewards(config)));
            return config;
        }

        // The screen is built last: reading the wallet may fail, and then zero balances would be a lie.
        private void StartGame(GameConfigModel config, CancellationToken sceneToken)
        {
            var storage = new JsonWalletStorage(Path.Combine(Application.persistentDataPath, WalletFileName));

            var round = new RoundController(config.Round, Delay, Random.Range, sceneToken);
            var rewards = new RewardController(config.RewardDrops, Random.Range);
            var wallet = new WalletController(storage);

            _screen.Initialize(_rewardCatalog);
            new GameFlowSystem(round, rewards, wallet, _screen).Run();
        }

        private IEnumerable<string> FindUnknownRewards(GameConfigModel config)
        {
            return config.RewardDrops
                .Where(drop => !_rewardCatalog.TryGet(drop.RewardId, out _))
                .Select(drop => $"Reward '{drop.RewardId}' is not in the catalog");
        }
    }
}
