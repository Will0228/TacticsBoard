using UnityEngine;

namespace TacticsBoard.InGame.Character
{
    public sealed class RookStrategy : ICharacterStrategy
    {
        private static readonly Vector2Int[] Directions = new[]
        {
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1),
            new Vector2Int(-1, 1)
        };

        void ICharacterStrategy.CalculateMovableRange(MoveRangeMap map)
        {
            var (ownY, ownX) = map.GetOwnTerritoryPosition();

            foreach (var dir in Directions)
            {
                int currentX = ownX;
                int currentY = ownY;

                var isEnd = false;
                while (!isEnd)
                {
                    currentX += dir.x;
                    currentY += dir.y;

                    if (map.GetCache()[currentY, currentX] == MapStatusType.None ||
                        (map.GetCache()[currentY, currentX] & MapStatusType.ExistAlly) != 0 ||
                        (map.GetCache()[currentY, currentX] & MapStatusType.ExistEnemy) != 0)
                    {
                        isEnd = true;
                    }

                    map.UpdateMovableArea(currentX, currentY);
                }
            }
        }
    }
}