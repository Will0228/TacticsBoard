using Cysharp.Threading.Tasks;
using R3;
using TacticsBoard.Core;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.GameSettingManager;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.OpponentTurn
{
    public sealed class OpponentTurnState : StateBase
    {
        private readonly TurnManager _turnManager;
        private readonly InGameCommonModel _commonModel;

        public OpponentTurnState(IObjectResolver resolver) : base(resolver)
        {
            _turnManager = resolver.Resolve<TurnManager>();
            _commonModel = resolver.Resolve<InGameCommonModel>();
            
            SetEvent();
        }

        private void SetEvent()
        {
            _turnManager.OnChangeTurnAsObservable
                .Subscribe(_ => SetNextState(InGameStateNameConstants.ReflectionTurnStateName))
                .AddTo(compositeDisposable);
        }

        protected override UniTask EnterAsync()
        {
            Debug.LogWarning("相手のターンです");
            _commonModel.SetIsMyTurn(false);
            return UniTask.CompletedTask;
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}