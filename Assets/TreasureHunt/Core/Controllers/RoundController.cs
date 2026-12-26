using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Core
{
    /// <summary>
    /// Rules of one round: chests, attempts, opening and its cancellation.
    /// Every operation changes the whole model first and raises events after that.
    /// </summary>
    public sealed class RoundController
    {
        public event Action RoundStarted;
        public event Action RoundWon;
        public event Action RoundLost;

        public event Action<int, ChestState> ChestStateChanged;

        public event Action<int> AttemptsChanged;

        public int ChestCount => _config.ChestCount;
        public float OpenDuration => _config.OpenDuration;

        public int MaxAttempts => _config.MaxAttempts;
        public int AttemptsLeft => _model.AttemptsLeft;

        private readonly RoundConfigModel _config;
        private readonly Func<float, CancellationToken, UniTask> _delay;
        private readonly Func<int, int, int> _randomRange;
        private readonly CancellationToken _sceneToken;

        private readonly RoundModel _model = new RoundModel();

        // Cancellation of the chest being opened right now, null when no chest is opening.
        private CancellationTokenSource _openingCancellation;

        /// <param name="delay">Waits for the given number of seconds, honours the token.</param>
        /// <param name="randomRange">Random integer in [min, max).</param>
        /// <param name="sceneToken">Cancelled when the scene is destroyed.</param>
        public RoundController(
            RoundConfigModel config,
            Func<float, CancellationToken, UniTask> delay,
            Func<int, int, int> randomRange,
            CancellationToken sceneToken)
        {
            _config = config;
            _delay = delay;
            _randomRange = randomRange;
            _sceneToken = sceneToken;
        }

        /// <summary>Ignored while a round is being played.</summary>
        public void StartRound()
        {
            if (_model.Phase == RoundPhase.Playing) return;

            ResetRound();
            RoundStarted?.Invoke();
        }

        /// <summary>Starts opening a closed chest and cancels the previous opening, if any.</summary>
        public void SelectChest(int index)
        {
            if (!CanOpen(index)) return;

            var previousIndex = Array.IndexOf(_model.Chests, ChestState.Opening);
            var previousCancellation = _openingCancellation;
            var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_sceneToken);

            // The previous chest is closed right here, not when its cancelled task resumes a frame later.
            if (previousIndex >= 0) MarkClosed(previousIndex);
            MarkOpening(index);
            _openingCancellation = cancellation;
            previousCancellation?.Cancel();

            if (previousIndex >= 0) RaiseChestStateChanged(previousIndex);
            RaiseChestStateChanged(index);

            OpenAsync(index, cancellation).Forget();
        }

        // Checked before the cancellation: a tap on an open chest must not interrupt the current opening.
        private bool CanOpen(int index)
        {
            return !_sceneToken.IsCancellationRequested
                && _model.Phase == RoundPhase.Playing
                && _model.Chests[index] == ChestState.Closed;
        }

        private async UniTaskVoid OpenAsync(int index, CancellationTokenSource cancellation)
        {
            if (await WaitForOpeningAsync(cancellation)) CompleteOpening(index);
        }

        /// <summary>Returns false when the opening was cancelled. Releases the cancellation source in any case.</summary>
        private async UniTask<bool> WaitForOpeningAsync(CancellationTokenSource cancellation)
        {
            try
            {
                await _delay(_config.OpenDuration, cancellation.Token);

                // The delay is passed in from outside and may ignore the token.
                return !cancellation.IsCancellationRequested;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                return false;
            }
            finally
            {
                // A newer opening may already own the field.
                if (_openingCancellation == cancellation) _openingCancellation = null;
                cancellation.Dispose();
            }
        }

        // The outcome goes first: an error while showing the chest must not cost the player the reward.
        // If the chest gets an opening animation, the screen needs its own delay before the win or loss text.
        // Do not swap the events for that.
        private void CompleteOpening(int index)
        {
            ApplyOpenResult(index);
            var phase = _model.Phase;

            if (phase == RoundPhase.Won) RoundWon?.Invoke();
            if (phase == RoundPhase.Lost) RoundLost?.Invoke();

            RaiseChestStateChanged(index);
            if (phase != RoundPhase.Won) AttemptsChanged?.Invoke(_model.AttemptsLeft);
        }

        // Always reports the current state: a subscriber may have changed it by selecting another chest.
        private void RaiseChestStateChanged(int index)
        {
            ChestStateChanged?.Invoke(index, _model.Chests[index]);
        }

        // The methods below only change the model and never raise events.

        private void ResetRound()
        {
            _model.Chests = new ChestState[_config.ChestCount];
            _model.WinningIndex = _randomRange(0, _config.ChestCount);
            _model.AttemptsLeft = _config.MaxAttempts;
            _model.Phase = RoundPhase.Playing;
        }

        private void MarkOpening(int index)
        {
            _model.Chests[index] = ChestState.Opening;
        }

        private void MarkClosed(int index)
        {
            _model.Chests[index] = ChestState.Closed;
        }

        private void ApplyOpenResult(int index)
        {
            if (index == _model.WinningIndex)
            {
                _model.Chests[index] = ChestState.Winning;
                _model.Phase = RoundPhase.Won;
                return;
            }

            _model.Chests[index] = ChestState.Empty;
            _model.AttemptsLeft--;
            if (_model.AttemptsLeft == 0) _model.Phase = RoundPhase.Lost;
        }
    }
}
