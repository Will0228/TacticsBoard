using UnityEngine;

namespace TacticsBoard.InGame.Character
{
    public sealed class BishopStategy : ICharacterStrategy
    {
        private static readonly Vector2Int[] Directions = new[]
        {
            new Vector2Int(1, 0),   // 右
            new Vector2Int(-1, 0),  // 左
            new Vector2Int(0, 1),   // 上
            new Vector2Int(0, -1)   // 下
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