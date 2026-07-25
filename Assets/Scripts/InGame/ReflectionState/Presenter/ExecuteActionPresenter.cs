using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPresenter
    {
        private readonly ExecuteActionView _view;
        private readonly ExecuteActionModel _model;

        [Inject]
        public ExecuteActionPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<ExecuteActionView>();
            _model = resolver.Resolve<ExecuteActionModel>();
        }
        
        public void MoveCharacter() => _view.MoveCharacter(_model.Target, _model.NextPosition);
    }
}