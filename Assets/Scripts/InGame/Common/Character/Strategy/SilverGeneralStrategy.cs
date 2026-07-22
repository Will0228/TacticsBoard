namespace TacticsBoard.InGame.Character
{
    public sealed class SilverGeneralStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();
            for (int j = -1; j <= 1; j++)
            {
                map.UpdateMovableArea(ownTerritoryX + j, ownTerritoryY + 1);
            }
            
            map.UpdateMovableArea(ownTerritoryX - 1, ownTerritoryY - 1);
            map.UpdateMovableArea(ownTerritoryX + 1, ownTerritoryY - 1);
        }
    }
}