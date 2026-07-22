namespace TacticsBoard.InGame.Character
{
    public sealed class KnightStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();

            map.UpdateMovableArea(ownTerritoryX - 1, ownTerritoryY + 1);
            map.UpdateMovableArea(ownTerritoryX + 1, ownTerritoryY + 1);
        }
    }
}