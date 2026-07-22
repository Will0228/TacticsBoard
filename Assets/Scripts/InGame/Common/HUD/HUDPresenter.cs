using R3;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class HUDPresenter
    {
        private readonly HUDModel _model;
        private readonly HUDView _view;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => _view.OnDisplayHandButtonClickedAsObservable;
        public Observable<Unit> OnDisplayOpponentUsedCardClickedAsObservable => _view.OnDisplayOpponentUsedCardClickedAsObservable;


        [Inject]
        public HUDPresenter(IObjectResolver resolver)
        {
            _model = resolver.Resolve<HUDModel>();
            _view = resolver.Resolve<HUDView>();
        }
    }
}