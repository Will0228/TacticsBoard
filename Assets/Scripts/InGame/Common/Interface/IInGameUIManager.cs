using System.Threading;
using Cysharp.Threading.Tasks;

namespace TacticsBoard.InGame.Common
{
    public interface IInGameUIManager
    {
        UniTask OpenDialogAsync(DialogType dialogType, CancellationToken cancellationToken);
        void CloseDialog();
    }
}