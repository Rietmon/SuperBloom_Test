using UnityEngine;

namespace TreasureHunt.Game
{
    /// <summary>How a reward looks. Amounts are balance and live in <see cref="GameConfigAsset"/>.</summary>
    [CreateAssetMenu(menuName = "Treasure Hunt/Reward Definition")]
    public sealed class RewardDefinitionAsset : ScriptableObject
    {
        public string Id => _id;
        public string Title => _title;
        public Sprite Icon => _icon;

        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private Sprite _icon;
    }
}
