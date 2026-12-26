using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Game
{
    public sealed class RewardCounterView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _text;

        private string _title;

        public void Initialize(string title, Sprite icon)
        {
            _title = title;
            _icon.sprite = icon;
        }

        public void Show(int balance)
        {
            _text.text = $"{_title}: {balance}";
        }
    }
}
