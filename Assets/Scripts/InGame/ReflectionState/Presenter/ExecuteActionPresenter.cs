using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPresenter
    {
        private readonly ExecuteActionView _view;
        private readonly ExecuteActionModel _model;
        
        public Vector2Int NextPosition => _model.NextPosition;
        public string CharacterId => _model.Target.Id;

        [Inject]
        public ExecuteActionPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<ExecuteActionView>();
            _model = resolver.Resolve<ExecuteActionModel>();
        }
        
        public void MoveCharacter()
        {
            _view.MoveCharacter(_model.Target, _model.NextPosition);
        }
    }
}