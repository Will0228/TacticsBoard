namespace TacticsBoard.InGame.Character
{
    public sealed class LanceStrategy : ICharacterStrategy
    {
        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownTerritoryY, ownTerritoryX) = map.GetOwnTerritoryPosition();

            var isEnd = false;
            while (!isEnd)
            {
                ownTerritoryY++;
                
                if (map.GetCache()[ownTerritoryY, ownTerritoryX] == MapStatusType.None ||
                    (map.GetCache()[ownTerritoryY, ownTerritoryX] & MapStatusType.ExistAlly) != 0 ||
                    (map.GetCache()[ownTerritoryY, ownTerritoryX] & MapStatusType.ExistEnemy) != 0)
                {
                    isEnd = true;
                }
                
                map.UpdateMovableArea(ownTerritoryX, ownTerritoryY);
            }
        }
    }
}