using TreasureHunt.Core;

namespace TreasureHunt.Game
{
    /// <summary>
    /// Glue between the controllers and the screen. Decides the order of calls,
    /// but holds no game state and no game rules.
    /// </summary>
    public sealed class GameFlowSystem
    {
        private readonly RoundController _round;
        private readonly RewardController _rewards;
        private readonly WalletController _wallet;
        private readonly IGameScreenView _screen;

        public GameFlowSystem(
            RoundController round,
            RewardController rewards,
            WalletController wallet,
            IGameScreenView screen)
        {
            _round = round;
            _rewards = rewards;
            _wallet = wallet;
            _screen = screen;
        }

        /// <summary>Called once. Everything it subscribes to lives as long as the scene, so there is no unsubscribe.</summary>
        public void Run()
        {
            SubscribeToScreen();
            SubscribeToControllers();
            ShowInitialState();
        }

        private void SubscribeToScreen()
        {
            _screen.StartClicked += OnStartClicked;
            _screen.ChestClicked += OnChestClicked;
        }

        private void SubscribeToControllers()
        {
            _round.RoundStarted += OnRoundStarted;
            _round.ChestStateChanged += OnChestStateChanged;
            _round.AttemptsChanged += OnAttemptsChanged;
            _round.RoundWon += OnRoundWon;
            _round.RoundLost += OnRoundLost;
            _wallet.BalanceChanged += OnBalanceChanged;
        }

        private void ShowInitialState()
        {
            foreach (var rewardId in _wallet.RewardIds)
            {
                _screen.ShowBalance(rewardId, _wallet.GetBalance(rewardId));
            }

            _screen.ShowMenu(_wallet.IsSaveCorrupted);
        }

        private void OnStartClicked()
        {
            _round.StartRound();
        }

        private void OnChestClicked(int index)
        {
            _round.SelectChest(index);
        }

        private void OnRoundStarted()
        {
            _screen.ShowRound(_round.ChestCount, _round.OpenDuration);
            _screen.ShowAttempts(_round.AttemptsLeft, _round.MaxAttempts);
        }

        private void OnChestStateChanged(int index, ChestState state)
        {
            _screen.ShowChest(index, state);
        }

        private void OnAttemptsChanged(int attemptsLeft)
        {
            _screen.ShowAttempts(attemptsLeft, _round.MaxAttempts);
        }

        private void OnRoundWon()
        {
            var reward = _rewards.Roll();
            var isSaved = _wallet.Add(reward);
            _screen.ShowWin(reward, isSaved);
        }

        private void OnRoundLost()
        {
            _screen.ShowLoss();
        }

        private void OnBalanceChanged(string rewardId, int balance)
        {
            _screen.ShowBalance(rewardId, balance);
        }
    }
}
