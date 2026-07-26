using TacticsBoard.InGame.Character;
using UnityEngine;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionView : MonoBehaviour
    {
        public void MoveCharacter(CharacterPresenter character, Vector2Int nextPosition)
        {
            character.ChangePosition(nextPosition);
            Debug.Log($"nextPosition : {nextPosition}");
        }
    }
}