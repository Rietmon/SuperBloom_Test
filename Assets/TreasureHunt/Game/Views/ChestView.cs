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
        [SerializeField] private Sprite _closedSprite;
        [SerializeField] private Sprite _emptySprite;
        [SerializeField] private Sprite _winningSprite;

        [SerializeField] private GameObject _progressBar;
        [SerializeField] private Image _progressFill;

        private int _index;

        private bool _isOpening;
        private float _openDuration;
        private float _openingTime;

        /// <summary>Called once, right after the chest is created.</summary>
        public void Initialize(int index)
        {
            _index = index;
            _button.onClick.AddListener(OnButtonClicked);
        }

        public void Show(ChestState state, float openDuration)
        {
            _image.sprite = GetSprite(state);

            _isOpening = state == ChestState.Opening;
            _openDuration = openDuration;
            _openingTime = 0f;

            _progressBar.SetActive(_isOpening);
            _progressFill.fillAmount = 0f;
        }

        private void Update()
        {
            if (!_isOpening) return;

            _openingTime += Time.deltaTime;
            _progressFill.fillAmount = Mathf.InverseLerp(0f, _openDuration, _openingTime);
        }

        private Sprite GetSprite(ChestState state)
        {
            switch (state)
            {
                case ChestState.Empty: return _emptySprite;
                case ChestState.Winning: return _winningSprite;
                default: return _closedSprite;
            }
        }

        private void OnButtonClicked()
        {
            Clicked?.Invoke(_index);
        }
    }
}
