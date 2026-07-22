using R3;
using VContainer;

namespace TacticsBoard.InGame.Loading
{
    public sealed class LoadingPresenter
    {
        private readonly LoadingView _view;
        
        public Observable<Unit> OnAnimationCompleteAsObservable => _view.OnAnimationCompleteAsObservable;
        
        [Inject]
        public LoadingPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<LoadingView>();
        }
        
        public void StartFadeOutAnimation() => _view.StartFadeOutAnimation();
    }
}