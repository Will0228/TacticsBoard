using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPhasePresenter
    {
        private readonly ExecuteActionPhaseView _view;
        private readonly ExecuteActionPhaseModel _model;

        [Inject]
        public ExecuteActionPhasePresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<ExecuteActionPhaseView>();
            _model = resolver.Resolve<ExecuteActionPhaseModel>();
        }
        
        public void MoveCharacter() => _view.MoveCharacter(_model.Target, _model.NextPosition);
    }
}