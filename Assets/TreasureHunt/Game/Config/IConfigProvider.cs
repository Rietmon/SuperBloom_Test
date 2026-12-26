using System.Threading;
using Cysharp.Threading.Tasks;
using TreasureHunt.Core;

namespace TreasureHunt.Game
{
    /// <summary>Source of the game balance. A server provider can replace the asset one without touching controllers.</summary>
    public interface IConfigProvider
    {
        UniTask<GameConfigModel> LoadAsync(CancellationToken cancellationToken);
    }
}
