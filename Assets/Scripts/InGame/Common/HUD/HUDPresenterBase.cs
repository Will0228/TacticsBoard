using R3;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public abstract class HUDPresenterBase
    {
        protected readonly HUDModel Model;
        protected readonly HUDView View;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => View.OnDisplayHandButtonClickedAsObservable;
        public Observable<Unit> OnDisplayOpponentUsedCardClickedAsObservable => View.OnDisplayOpponentUsedCardClickedAsObservable;

        [Inject]
        public HUDPresenterBase(IObjectResolver resolver)
        {
            Model = resolver.Resolve<HUDModel>();
            View = resolver.Resolve<HUDView>();
        }
    }
}