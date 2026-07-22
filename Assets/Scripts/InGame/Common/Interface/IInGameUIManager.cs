using Cysharp.Threading.Tasks;

namespace TacticsBoard.InGame.Common
{
    public interface IInGameUIManager
    {
        UniTask OpenDialog(DialogType dialogType);
        void CloseDialog();
    }
}