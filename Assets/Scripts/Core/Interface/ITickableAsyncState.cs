namespace TacticsBoard.Core
{
    public interface ITickableAsyncState : IAsyncState
    {
        void ManualUpdate();
    }
}