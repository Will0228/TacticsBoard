using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Photon.Pun;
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
        private readonly PhotonConnector _photonConnector;
        private readonly InGameManager _inGameManager;
        private readonly InGameDefaultDataStore  _defaultDataStore;
        
        [Inject]
        public LoadingState(IObjectResolver resolver) : base(resolver)
        {
            _resolver = resolver;
            _presenter = resolver.Resolve<LoadingPresenter>();
            _photonConnector = resolver.Resolve<PhotonConnector>();
            _inGameManager = resolver.Resolve<InGameManager>();
            _defaultDataStore = resolver.Resolve<InGameDefaultDataStore>();
        }
        
        private void SetEvent()
        {
            _presenter.OnAnimationCompleteAsObservable
                .Subscribe(OnCompletedFadeOutAnimation)
                .AddTo(compositeDisposable);
            
            _photonConnector.OnGameStartReadyAsObservable
                .SubscribeAwait((_, ct) => OnCompletedConnectOnlineAsync(ct))
                .AddTo(compositeDisposable);
        }
        
        protected override async UniTask EnterAsync()
        {
            SetEvent();
        }

        private async UniTask OnCompletedConnectOnlineAsync(CancellationToken token)
        {
            _defaultDataStore.SetDefaultData(PhotonNetwork.IsMasterClient);
            await _inGameManager.InitializeAsync(token);
            _presenter.StartFadeOutAnimation();
        }

        private void OnCompletedFadeOutAnimation(Unit _)
        {
            if (PhotonNetwork.IsMasterClient)
            {
                SetNextState(InGameStateNameConstants.MyTurnStateName);
            }
            else
            {
                SetNextState(InGameStateNameConstants.OpponentTurnStateName);
            }
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}