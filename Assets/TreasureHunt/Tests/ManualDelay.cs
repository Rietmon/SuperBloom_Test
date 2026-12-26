using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TreasureHunt.Tests
{
    /// <summary>Replaces the timer: every wait ends when the test says so. Waits are numbered in the order they began.</summary>
    internal sealed class ManualDelay
    {
        public int Count => _waits.Count;

        private readonly List<(UniTaskCompletionSource Source, CancellationToken Token)> _waits =
            new List<(UniTaskCompletionSource, CancellationToken)>();

        public UniTask Wait(float seconds, CancellationToken cancellationToken)
        {
            var source = new UniTaskCompletionSource();
            _waits.Add((source, cancellationToken));
            return source.Task;
        }

        /// <summary>Works like UniTask.Delay: a cancelled wait learns about it only when it is resumed.</summary>
        public void Resume(int index)
        {
            var (source, token) = _waits[index];
            if (token.IsCancellationRequested) source.TrySetCanceled(token);
            else source.TrySetResult();
        }

        /// <summary>Works like a timer that does not check the token.</summary>
        public void ResumeIgnoringToken(int index)
        {
            _waits[index].Source.TrySetResult();
        }
    }
}
