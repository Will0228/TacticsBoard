namespace TacticsBoard.InGame.Character
{
    public sealed class PawnStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();
            map.UpdateMovableArea(ownTerritoryX, ownTerritoryY + 1);
        }
    }
}