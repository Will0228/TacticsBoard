using R3;
using TacticsBoard.Common;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame.Common
{
    public sealed class UsedCardModalController : IInitializable
    {
        private readonly UsedCardModalPresenter _presenter;
        private readonly IInGameUIManager _uiManager;
        private readonly LifetimeScope _lifetimeScope;
        private readonly CommonModalView _commonModalView;

        [Inject]
        public UsedCardModalController(IObjectResolver resolver)
        {
            _presenter = resolver.Resolve<UsedCardModalPresenter>();
            _uiManager = resolver.Resolve<IInGameUIManager>();
            _lifetimeScope = resolver.Resolve<LifetimeScope>();
            _commonModalView = resolver.Resolve<CommonModalView>();
        }

        void IInitializable.Initialize() => SetEvent();
        
        private void SetEvent()
        {
            _commonModalView.OnClickCloseButtonAsObservable
                .Subscribe(_ => _uiManager.CloseDialog())
                .AddTo(_lifetimeScope);
        }
    }
}