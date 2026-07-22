namespace TacticsBoard.InGame.Character
{
    public sealed class GoldGeneralStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();
            
            map.UpdateMovableArea(ownTerritoryX - 1, ownTerritoryY + 1);
            map.UpdateMovableArea(ownTerritoryX, ownTerritoryY + 1);
            map.UpdateMovableArea(ownTerritoryX + 1, ownTerritoryY + 1);
            
            map.UpdateMovableArea(ownTerritoryX + 1, ownTerritoryY);
            map.UpdateMovableArea(ownTerritoryX - 1, ownTerritoryY);
            
            map.UpdateMovableArea(ownTerritoryX, ownTerritoryY - 1);
        }
    }
}