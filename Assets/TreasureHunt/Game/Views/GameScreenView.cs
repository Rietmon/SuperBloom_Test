using System;
using TMPro;
using TreasureHunt.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt.Game
{
    /// <summary>Root view of the single game screen, owns the smaller views. Knows nothing about controllers.</summary>
    public sealed class GameScreenView : MonoBehaviour, IGameScreenView
    {
        public event Action StartClicked;
        public event Action<int> ChestClicked;

        [SerializeField] private Button _startButton;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private TMP_Text _attemptsText;

        [SerializeField] private ChestBoardView _board;
        [SerializeField] private RewardCountersView _counters;

        private RewardCatalogAsset _rewardCatalog;

        public void Initialize(RewardCatalogAsset rewardCatalog)
        {
            _rewardCatalog = rewardCatalog;

            _startButton.onClick.AddListener(OnStartButtonClicked);
            _board.ChestClicked += OnChestClicked;
            _counters.Initialize(rewardCatalog);
        }

        /// <summary>The game is not ready yet or failed to load, so it cannot be started.</summary>
        public void ShowBootStatus(BootStatus status)
        {
            SetStartAvailable(false);
            SetStatus(status == BootStatus.Loading ? "Loading..." : "Can't load the game");
        }

        public void ShowMenu(bool isSaveCorrupted)
        {
            SetStartAvailable(true);
            SetStatus(isSaveCorrupted ? "The save file is damaged\nStarting from zero" : string.Empty);
        }

        public void ShowRound(int chestCount, float openDuration)
        {
            SetStartAvailable(false);
            SetStatus(string.Empty);
            _board.ShowBoard(chestCount, openDuration);
        }

        public void ShowWin(Reward reward, bool isSaved)
        {
            SetStartAvailable(true);
            SetStatus(FormatWin(reward, isSaved));
        }

        public void ShowLoss()
        {
            SetStartAvailable(true);
            SetStatus("Game Over! Out of Attempts!");
        }

        public void ShowChest(int index, ChestState state)
        {
            _board.ShowChest(index, state);
        }

        public void ShowAttempts(int attemptsLeft, int maxAttempts)
        {
            _attemptsText.text = $"Remaining Attempts: {attemptsLeft} / {maxAttempts}";
        }

        public void ShowBalance(string rewardId, int balance)
        {
            _counters.ShowBalance(rewardId, balance);
        }

        private void SetStartAvailable(bool isAvailable)
        {
            _startButton.interactable = isAvailable;
        }

        private void SetStatus(string text)
        {
            _statusText.text = text;
        }

        private string FormatWin(Reward reward, bool isSaved)
        {
            // The boot has already checked that every reward of the config is in the catalog.
            _rewardCatalog.TryGet(reward.Id, out var definition);

            var text = $"You Win! +{reward.Amount} {definition.Title}";
            return isSaved ? text : $"{text}\nProgress not saved";
        }

        private void OnStartButtonClicked()
        {
            StartClicked?.Invoke();
        }

        private void OnChestClicked(int index)
        {
            ChestClicked?.Invoke(index);
        }
    }
}
