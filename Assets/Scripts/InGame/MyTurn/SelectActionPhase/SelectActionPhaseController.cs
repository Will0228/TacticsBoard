using InGame.MyTurn.SelectAction.Model;
using TacticsBoard.InGame.Base;
using TacticsBoard.InGame.Presenter;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectActionPhaseController : InGamePhaseControllerBase
    {
        // 常に描画
        private readonly OperableHUDPresenter _operableHUDPresenter;
        
        // どれか1つのみが描画
        private readonly HandCheckScreenPresenter _handCheckScreenPresenter;
        
        [Inject]
        public SelectActionPhaseController(IObjectResolver resolver)
        {
            _handCheckScreenPresenter = resolver.Resolve<HandCheckScreenPresenter>();
            _operableHUDPresenter = resolver.Resolve<OperableHUDPresenter>();
        }

        public override void Initialize()
        {
            Bind();
        }

        private void Bind()
        {
            // _operableHUDPresenter.OnDisplayHandButtonClickedAsObservable
            //     .Subscribe(_ => _handCheckScreenPresenter.Display())
            //     .AddTo(disposable);
        }
    }
}