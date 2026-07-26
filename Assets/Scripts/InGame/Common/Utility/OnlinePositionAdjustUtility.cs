using UnityEngine;

namespace TacticsBoard.InGame.Utility
{
    public sealed class OnlinePositionAdjustUtility
    {
        public Vector2Int GetReversePosition(Vector2Int position)
        {
            // 0を中心に設定しているので反転するだけ
            return new Vector2Int(-position.x, -position.y);
        }
    }
}