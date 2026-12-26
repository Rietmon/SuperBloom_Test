using System;
using System.Collections.Generic;
using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>Game balance edited in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Game Config")]
    public sealed class GameConfigAsset : ScriptableObject
    {
        public int ChestCount => _chestCount;
        public int MaxAttempts => _maxAttempts;
        public float OpenDuration => _openDuration;

        public IReadOnlyList<RewardDrop> RewardDrops => _rewardDrops;

        [SerializeField] private int _chestCount = 9;
        [SerializeField] private int _maxAttempts = 3;
        [SerializeField, Tooltip("Seconds")] private float _openDuration = 2f;

        [SerializeField] private List<RewardDrop> _rewardDrops = new List<RewardDrop>();

        [Serializable]
        public sealed class RewardDrop
        {
            public RewardDefinitionAsset Reward => _reward;
            public int MinAmount => _minAmount;
            public int MaxAmount => _maxAmount;

            // A reference instead of an id string, so the id cannot be mistyped.
            [SerializeField] private RewardDefinitionAsset _reward;
            [SerializeField] private int _minAmount;
            [SerializeField] private int _maxAmount;
        }
    }
}
