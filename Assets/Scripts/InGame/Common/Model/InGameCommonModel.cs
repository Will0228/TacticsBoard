namespace TacticsBoard.InGame.Common
{
    public sealed class InGameCommonModel
    {
        public bool IsMyTurn { get; private set; }
        
        public void SetIsMyTurn(bool isMyTurn)
        {
            IsMyTurn = isMyTurn;
        }
    }
}