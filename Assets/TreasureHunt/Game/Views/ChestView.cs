using System;
using TreasureHunt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Game
{
    /// <summary>Shows one chest and reports taps. The opening progress is only a picture, the controller owns the result.</summary>
    public sealed class ChestView : MonoBehaviour
    {
        public event Action<int> Clicked;

        [SerializeField] private Button _button;

        [SerializeField] private Image _image;
        [SerializeField] private Image _progress;

        private int _index;

        /// <summary>Called once, right after the chest is created.</summary>
        public void Initialize(int index)
        {
            _index = index;
            _button.onClick.AddListener(OnButtonClicked);
        }

        public void Show(ChestState state, float openDuration)
        {
            // TODO: sprite per state, fill the progress during openDuration while Opening.
            throw new NotImplementedException();
        }

        private void OnButtonClicked()
        {
            Clicked?.Invoke(_index);
        }
    }
}
