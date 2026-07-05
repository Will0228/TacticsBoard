namespace TacticsBoard.InGame.Common
{
    public interface IInGameUIManager
    {
        void OpenDialog(DialogType dialogType);
        void CloseDialog();
    }
}