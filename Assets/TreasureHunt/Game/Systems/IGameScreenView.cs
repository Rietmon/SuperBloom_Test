using System;
using TreasureHunt.Core;

namespace TreasureHunt.Game
{
    /// <summary>Everything the game flow needs from the screen.</summary>
    public interface IGameScreenView
    {
        event Action StartClicked;
        event Action<int> ChestClicked;

        void ShowMenu(bool isSaveCorrupted);
        void ShowRound(int chestCount, float openDuration);
        void ShowWin(Reward reward, bool isSaved);
        void ShowLoss();

        void ShowChest(int index, ChestState state);

        void ShowAttempts(int attemptsLeft, int maxAttempts);
        void ShowBalance(string rewardId, int balance);
    }
}
