using Cysharp.Threading.Tasks;

namespace TacticsBoard.Core
{
    public interface IAsyncState
    {
        UniTask EnterAsync();
        UniTask ExitAsync();
    }
}