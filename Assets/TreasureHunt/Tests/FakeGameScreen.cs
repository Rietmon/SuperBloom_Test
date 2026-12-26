using System;
using System.Collections.Generic;
using TreasureHunt.Core;
using TreasureHunt.Game;

namespace TreasureHunt.Tests
{
    /// <summary>Replaces the real screen: writes down everything it was told to show and taps when the test says so.</summary>
    internal sealed class FakeGameScreen : IGameScreenView
    {
        public event Action StartClicked;
        public event Action<int> ChestClicked;

        public List<string> Shown { get; } = new List<string>();

        public void ClickStart()
        {
            StartClicked?.Invoke();
        }

        public void ClickChest(int index)
        {
            ChestClicked?.Invoke(index);
        }

        public void ShowMenu(bool isSaveCorrupted)
        {
            Shown.Add(isSaveCorrupted ? "Menu, save is corrupted" : "Menu");
        }

        public void ShowRound(int chestCount, float openDuration)
        {
            Shown.Add($"Round of {chestCount}");
        }

        public void ShowWin(Reward reward, bool isSaved)
        {
            Shown.Add($"Win {reward.Amount} {reward.Id}, saved: {isSaved}");
        }

        public void ShowLoss()
        {
            Shown.Add("Loss");
        }

        public void ShowChest(int index, ChestState state)
        {
            Shown.Add($"Chest {index} {state}");
        }

        public void ShowAttempts(int attemptsLeft, int maxAttempts)
        {
            Shown.Add($"Attempts {attemptsLeft}/{maxAttempts}");
        }

        public void ShowBalance(string rewardId, int balance)
        {
            Shown.Add($"Balance {balance} {rewardId}");
        }
    }
}
