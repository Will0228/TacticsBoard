using Cysharp.Threading.Tasks;
using TacticsBoard.Core;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.Result
{
    public sealed class GameResultState : StateBase
    {
        [Inject]
        public GameResultState(IObjectResolver resolver) : base(resolver)
        {
        }

        protected override UniTask EnterAsync()
        {
            Debug.Log("リザルト画面に遷移しました");
            return UniTask.CompletedTask;
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}