using UnityEngine;

namespace TacticsBoard.InGame.Character
{
    public sealed class CharacterView : MonoBehaviour
    {
        public void SetDefaultPosition(Vector2Int position, float yPosition)
        {
            transform.position = new Vector3(position.x, yPosition, position.y);
        }

        public void ChangePosition(Vector2Int position)
        {
            transform.position = new Vector3(position.x, transform.position.y, position.y);
        }
    }
}