using TacticsBoard.InGame.Utility;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPresenter
    {
        private readonly ExecuteActionView _view;
        private readonly ExecuteActionModel _model;
        private readonly OnlinePositionAdjustUtility _onlinePositionAdjustUtility;

        [Inject]
        public ExecuteActionPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<ExecuteActionView>();
            _model = resolver.Resolve<ExecuteActionModel>();
            _onlinePositionAdjustUtility = resolver.Resolve<OnlinePositionAdjustUtility>();
        }
        
        public void MoveCharacter()
        {
            var nextPosition = _model.NextPosition;
            if (!_model.IsMyAction)
            {
                nextPosition = _onlinePositionAdjustUtility.GetReversePosition(nextPosition);
            }
            _view.MoveCharacter(_model.Target, nextPosition);
        }
    }
}