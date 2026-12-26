using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>Every reward the client can show, in the order of the counters on screen.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Reward Catalog")]
    public sealed class RewardCatalogAsset : ScriptableObject
    {
        public IReadOnlyList<RewardDefinitionAsset> Rewards => _rewards;

        [SerializeField] private List<RewardDefinitionAsset> _rewards = new List<RewardDefinitionAsset>();

        public bool TryGet(string id, out RewardDefinitionAsset definition)
        {
            definition = _rewards.Find(reward => reward.Id == id);
            return definition != null;
        }

        /// <summary>Checked once at launch. Returns nothing when the catalog is valid.</summary>
        public IEnumerable<string> FindErrors()
        {
            var ids = new HashSet<string>();

            for (var i = 0; i < _rewards.Count; i++)
            {
                var reward = _rewards[i];

                if (reward == null) yield return $"Element {i} is empty";
                else if (string.IsNullOrWhiteSpace(reward.Id)) yield return $"'{reward.name}' has no id";
                else if (!ids.Add(reward.Id)) yield return $"id '{reward.Id}' is used more than once";
            }
        }
    }
}
