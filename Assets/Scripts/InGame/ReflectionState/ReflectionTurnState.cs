using Cysharp.Threading.Tasks;
using TacticsBoard.Core;
using TacticsBoard.InGame.MyTurn;
using VContainer;

namespace TacticsBoard.InGame.ReflectionTurn
{
    public sealed class ReflectionTurnState : StateBase
    {
        private readonly ExecuteActionPresenter _presenter;
        
        public ReflectionTurnState(IObjectResolver resolver) : base(resolver)
        {
            _presenter = resolver.Resolve<ExecuteActionPresenter>();
        }

        protected override UniTask EnterAsync()
        {
            _presenter.MoveCharacter();
            return UniTask.CompletedTask;
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}