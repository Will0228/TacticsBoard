using System;
using Cysharp.Threading.Tasks;

namespace TacticsBoard.Core
{
    public interface IAsyncState : IDisposable
    {
        UniTask EnterAsync();
        UniTask ExitAsync();
    }
}