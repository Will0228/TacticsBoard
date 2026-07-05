using R3;
using TacticsBoard.InGame.Model;
using TacticsBoard.InGame.View;
using VContainer;

namespace TacticsBoard.InGame.Presenter
{
    public sealed class OnlyCheckHUDPresenter
    {
        private readonly HUDModel _model;
        private readonly HUDView _view;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => _view.OnDisplayHandButtonClickedAsObservable;
        
        [Inject]
        public OnlyCheckHUDPresenter(IObjectResolver resolver)
        {
            _model = resolver.Resolve<HUDModel>();
            _view = resolver.Resolve<HUDView>();
        }
    }
}