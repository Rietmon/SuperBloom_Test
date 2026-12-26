using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>Creates and updates one counter per reward of the catalog.</summary>
    public sealed class RewardCountersView : MonoBehaviour
    {
        [SerializeField] private Transform _root;
        [SerializeField] private RewardCounterView _counterPrefab;

        private readonly Dictionary<string, RewardCounterView> _counters = new Dictionary<string, RewardCounterView>();

        public void Initialize(RewardCatalogAsset rewardCatalog)
        {
            foreach (var reward in rewardCatalog.Rewards)
            {
                _counters.Add(reward.Id, CreateCounter(reward));
            }
        }

        /// <summary>Ignores rewards that are not in the catalog, e.g. removed ones left in an old save.</summary>
        public void ShowBalance(string rewardId, int balance)
        {
            if (_counters.TryGetValue(rewardId, out var counter)) counter.Show(balance);
        }

        private RewardCounterView CreateCounter(RewardDefinitionAsset reward)
        {
            var counter = Instantiate(_counterPrefab, _root);
            counter.Initialize(reward.Title, reward.Icon);
            counter.Show(0);
            return counter;
        }
    }
}
