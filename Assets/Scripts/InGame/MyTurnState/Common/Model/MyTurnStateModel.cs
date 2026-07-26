using TacticsBoard.InGame.Character;
using UnityEngine;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class MyTurnStateModel
    {
        public Vector2Int CachedNextPosition { get; private set; }
        public CharacterPresenter CachedTarget { get; private set; }
        
        public void SetData(Vector2Int nextPosition, CharacterPresenter target)
        {
            CachedNextPosition = nextPosition;
            CachedTarget = target;
        }
    }
}