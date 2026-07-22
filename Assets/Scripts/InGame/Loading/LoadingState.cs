using System;
using Cysharp.Threading.Tasks;
using R3;
using TacticsBoard.Core;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.GameSettingManager;
using VContainer;

namespace TacticsBoard.InGame.Loading
{
    public sealed class LoadingState : StateBase
    {
        private readonly IObjectResolver _resolver;
        private readonly LoadingPresenter _presenter;
        private readonly InGameManager _inGameManager;
        
        [Inject]
        public LoadingState(IObjectResolver resolver) : base(resolver)
        {
            _resolver = resolver;
            _presenter = resolver.Resolve<LoadingPresenter>();
            _inGameManager = resolver.Resolve<InGameManager>();
        }
        
        private void SetEvent()
        {
            _presenter.OnAnimationCompleteAsObservable
                .Subscribe(OnCompletedFadeOutAnimation)
                .AddTo(compositeDisposable);
        }
        
        protected override async UniTask EnterAsync()
        {
            SetEvent();
            
            await _inGameManager.InitializeAsync();
            
            _presenter.StartFadeOutAnimation();
        }

        private void OnCompletedFadeOutAnimation(Unit _)
        {
            SetNextState(InGameStateNameConstants.MyTurnStateName);
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}