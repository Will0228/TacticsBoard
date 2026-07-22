using TacticsBoard.InGame.Character;
using UnityEngine;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPhaseModel
    {
        public Vector2Int NextPosition { get; private set; }
        public CharacterPresenter Target { get; private set; }
        
        public void SetData(Vector2Int nextPosition, CharacterPresenter target)
        {
            NextPosition = nextPosition;
            Target = target;
        }
    }
}