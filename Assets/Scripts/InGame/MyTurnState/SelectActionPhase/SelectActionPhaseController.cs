using R3;
using TacticsBoard.InGame.Base;
using TacticsBoard.InGame.Common;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectActionPhaseController : InGamePhaseControllerBase
    {
        private readonly IInGameUIManager _inGameUIManager;
        
        // 常に描画
        private readonly HUDPresenter _hudPresenter;
        
        // どれか1つのみが描画
        // private readonly HandCheckScreenPresenter _handCheckScreenPresenter;
        
        [Inject]
        public SelectActionPhaseController(IObjectResolver resolver)
        {
            _inGameUIManager = resolver.Resolve<IInGameUIManager>();
            // _handCheckScreenPresenter = resolver.Resolve<HandCheckScreenPresenter>();
            _hudPresenter = resolver.Resolve<HUDPresenter>();
        }

        public override void Initialize(bool isFirstTransition)
        {
            Bind();
        }

        private void Bind()
        {
            // _hudPresenter.OnDisplayOpponentUsedCardClickedAsObservable
            //     .Subscribe(_ => OnDisplayOpponentUsedCardButtonClicked())
            //     .AddTo(compositeDisposable);

            _hudPresenter.OnDisplayOpponentUsedCardClickedAsObservable
                .Subscribe(_ => onEndSubject.OnNext(Unit.Default))
                // .Subscribe(_ => _inGameUIManager.OpenDialog(DialogType.UsedCardDialog))
                .AddTo(disposable);
        }
    }
}