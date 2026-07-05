using R3;
using TacticsBoard.InGame.Model;
using TacticsBoard.InGame.View;
using VContainer;

namespace InGame.MyTurn.SelectAction.Model
{
    internal sealed class OperableHUDPresenter
    {
        private readonly HUDModel _model;
        private readonly HUDView _view;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => _view.OnDisplayHandButtonClickedAsObservable;
        
        [Inject]
        public OperableHUDPresenter(IObjectResolver resolver)
        {
            _model = resolver.Resolve<HUDModel>();
            _view = resolver.Resolve<HUDView>();
        }
    }
}