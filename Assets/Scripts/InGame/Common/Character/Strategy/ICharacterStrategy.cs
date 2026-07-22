namespace TacticsBoard.InGame.Character
{
    public interface ICharacterStrategy
    {
        void CalculateMovableRange(MoveRangeMap map);
    }
}