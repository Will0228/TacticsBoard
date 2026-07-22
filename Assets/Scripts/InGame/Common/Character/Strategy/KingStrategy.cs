namespace TacticsBoard.InGame.Character
{
    public sealed class KingStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }
                    
                    map.UpdateMovableArea(ownTerritoryX + j, ownTerritoryY + i);
                }
            }
        }
    }
}