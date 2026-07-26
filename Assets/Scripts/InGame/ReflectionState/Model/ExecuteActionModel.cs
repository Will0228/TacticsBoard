using TacticsBoard.InGame.Character;
using UnityEngine;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionModel
    {
        public Vector2Int NextPosition { get; private set; }
        public CharacterPresenter Target { get; private set; }
        public bool IsMyAction { get; private set; }
        
        public void SetData(Vector2Int nextPosition, CharacterPresenter target, bool isMyAction)
        {
            NextPosition = nextPosition;
            Target = target;
            IsMyAction = isMyAction;
        }
    }
}