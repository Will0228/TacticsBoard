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
        private readonly InGameManager _inGameManager;
        private readonly PhotonConnector _photonConnector;
        
        [Inject]
        public LoadingState(IObjectResolver resolver) : base(resolver)
        {
            _resolver = resolver;
            _presenter = resolver.Resolve<LoadingPresenter>();
            _inGameManager = resolver.Resolve<InGameManager>();
            _photonConnector = resolver.Resolve<PhotonConnector>();
        }
        
        private void SetEvent()
        {
            _presenter.OnAnimationCompleteAsObservable
                .Subscribe(OnCompletedFadeOutAnimation)
                .AddTo(compositeDisposable);
            
            _photonConnector.OnJoinedRoomAsObservable
                .SubscribeAwait((_, ct) => OnCompletedConnectOnlineAsync(ct))
                .AddTo(compositeDisposable);
        }
        
        protected override async UniTask EnterAsync()
        {
            SetEvent();
            // FIXME
            // Photonの接続と比較して両方終わっていないとOnCompletedConnectOnlineAsync呼んじゃだめ
            _inGameManager.InitializeAsync().Forget();
        }

        private async UniTask OnCompletedConnectOnlineAsync(CancellationToken token)
        {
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