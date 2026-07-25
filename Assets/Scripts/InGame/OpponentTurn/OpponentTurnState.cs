using Cysharp.Threading.Tasks;
using TacticsBoard.Core;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.OpponentTurn
{
    public sealed class OpponentTurnState : StateBase
    {
        public OpponentTurnState(IObjectResolver resolver) : base(resolver)
        {
        }

        protected override UniTask EnterAsync()
        {
            Debug.LogWarning("相手のターンです");
            return UniTask.CompletedTask;
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}