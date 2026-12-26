using System;
using System.Collections.Generic;
using TreasureHunt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Game
{
    /// <summary>Creates the chests, reuses them between rounds and reports taps by chest index.</summary>
    [RequireComponent(typeof(GridLayoutGroup))]
    public sealed class ChestBoardView : MonoBehaviour
    {
        public event Action<int> ChestClicked;

        [SerializeField] private float _maxCellSize = 260f;

        [SerializeField] private ChestView _chestPrefab;

        private readonly List<ChestView> _chests = new List<ChestView>();

        private GridLayoutGroup _grid;

        private int _chestCount;
        private float _openDuration;

        private static float GetCellSize(float areaSize, float spacing, int cellCount)
        {
            return (areaSize - spacing * (cellCount - 1)) / cellCount;
        }

        /// <summary>Shows a new board where every chest is closed.</summary>
        public void ShowBoard(int chestCount, float openDuration)
        {
            _chestCount = chestCount;
            _openDuration = openDuration;

            CreateMissingChests();
            FitGrid();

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

        private void Awake()
        {
            _grid = GetComponent<GridLayoutGroup>();
        }

        // The window was resized or the phone was rotated.
        private void OnRectTransformDimensionsChange()
        {
            if (_chestCount > 0) FitGrid();
        }

        // Existing chests are kept, so each one is initialized and subscribed exactly once.
        private void CreateMissingChests()
        {
            while (_chests.Count < _chestCount)
            {
                var chest = Instantiate(_chestPrefab, _grid.transform);
                chest.Initialize(_chests.Count);
                chest.Clicked += OnChestClicked;
                _chests.Add(chest);
            }
        }

        // Tries every number of columns, so any count fits without scrolling. The biggest chests win.
        // Several options usually reach the maximum size: then the one with the fewest gaps in the last row wins.
        private void FitGrid()
        {
            var area = ((RectTransform)_grid.transform).rect.size;
            var bestColumns = 1;
            var bestSize = 0f;
            var bestGaps = int.MaxValue;

            for (var columns = 1; columns <= _chestCount; columns++)
            {
                var rows = Mathf.CeilToInt((float)_chestCount / columns);
                var size = Mathf.Min(
                    GetCellSize(area.x, _grid.spacing.x, columns),
                    GetCellSize(area.y, _grid.spacing.y, rows),
                    _maxCellSize);
                var gaps = rows * columns - _chestCount;

                if (size < bestSize || (size == bestSize && gaps > bestGaps)) continue;

                bestColumns = columns;
                bestSize = size;
                bestGaps = gaps;
            }

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = bestColumns;
            _grid.cellSize = Vector2.one * bestSize;
        }

        private void OnChestClicked(int index)
        {
            ChestClicked?.Invoke(index);
        }
    }
}
