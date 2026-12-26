using System;
using System.Collections.Generic;
using TreasureHunt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Game
{
    /// <summary>Creates the chests, reuses them between rounds and reports taps by chest index.</summary>
    public sealed class ChestBoardView : MonoBehaviour
    {
        public event Action<int> ChestClicked;

        [SerializeField] private GridLayoutGroup _grid;
        [SerializeField] private ChestView _chestPrefab;

        private readonly List<ChestView> _chests = new List<ChestView>();

        private float _openDuration;

        /// <summary>Shows a new board where every chest is closed.</summary>
        public void ShowBoard(int chestCount, float openDuration)
        {
            _openDuration = openDuration;

            CreateMissingChests(chestCount);
            FitGrid(chestCount);

            for (var i = 0; i < _chests.Count; i++)
            {
                _chests[i].gameObject.SetActive(i < chestCount);
                ShowChest(i, ChestState.Closed);
            }
        }

        public void ShowChest(int index, ChestState state)
        {
            _chests[index].Show(state, _openDuration);
        }

        // Existing chests are kept, so each one is initialized and subscribed exactly once.
        private void CreateMissingChests(int chestCount)
        {
            while (_chests.Count < chestCount)
            {
                var chest = Instantiate(_chestPrefab, _grid.transform);
                chest.Initialize(_chests.Count);
                chest.Clicked += OnChestClicked;
                _chests.Add(chest);
            }
        }

        private void FitGrid(int chestCount)
        {
            // TODO: pick the number of columns and the cell size so that any count fits without scrolling.
            throw new NotImplementedException();
        }

        private void OnChestClicked(int index)
        {
            ChestClicked?.Invoke(index);
        }
    }
}
