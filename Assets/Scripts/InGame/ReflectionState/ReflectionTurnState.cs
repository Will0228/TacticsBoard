using Cysharp.Threading.Tasks;
using TacticsBoard.Core;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.MyTurn;
using VContainer;

namespace TacticsBoard.InGame.ReflectionTurn
{
    public sealed class ReflectionTurnState : StateBase
    {
        private readonly ExecuteActionPresenter _presenter;
        private readonly InGameCommonModel _commonModel;
        private readonly BoardModel _boardModel;
        
        public ReflectionTurnState(IObjectResolver resolver) : base(resolver)
        {
            _presenter = resolver.Resolve<ExecuteActionPresenter>();
            _commonModel = resolver.Resolve<InGameCommonModel>();
            _boardModel = resolver.Resolve<BoardModel>();
        }

        protected override UniTask EnterAsync()
        {
            _presenter.MoveCharacter();
            var (isMyTeamKingDefeated, isOpponentTeamKingDefeated) = _boardModel.UpdatePosition(_presenter.CharacterId, _presenter.NextPosition);
            if (isMyTeamKingDefeated || isOpponentTeamKingDefeated)
            {
                SetNextState(InGameStateNameConstants.GameResultStateName);
            }
            else
            {
                SetNextState(_commonModel.IsMyTurn ? InGameStateNameConstants.OpponentTurnStateName : InGameStateNameConstants.MyTurnStateName);
            }
            return UniTask.CompletedTask;
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}