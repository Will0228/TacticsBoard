namespace TacticsBoard.Core
{
    public interface IStateFactory
    {
        IAsyncState Create(string stateName);
    }
}