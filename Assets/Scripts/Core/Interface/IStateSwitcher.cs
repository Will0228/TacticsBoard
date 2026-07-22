using Cysharp.Threading.Tasks;

namespace TacticsBoard.Core
{
    public interface IStateSwitcher
    {
        UniTask ChangeStateAsync(string nextStateName);
    }
}