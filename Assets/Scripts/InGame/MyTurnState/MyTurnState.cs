using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using InGame.MyTurn.DrawPhase;
using R3;
using TacticsBoard.Common;
using TacticsBoard.Core;
using TacticsBoard.InGame.Base;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.GameSettingManager;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class MyTurnState : TickableStateBase
    {
        private const string MY_TURN_DIRECTION_PREFAB_KEY = "InGame_StartPlayerTurnDirection";
        private const string MY_TURN_DIRECTION_TEXT = "Your Turn";
        
        private readonly IObjectResolver _resolver;
        private readonly TurnManager _turnManager;
        private readonly MyTurnStateModel _model;
        private readonly InGameCommonModel _commonModel;
        private readonly List<InGamePhaseControllerBase> _controllerQueue = new();
        private readonly IAddressableAssetLoader  _assetLoader;
        
        private int _currentPhaseIndex;
        
        private CompositeDisposable _phaseDisposable = new();

        [Inject]
        public MyTurnState(IObjectResolver resolver) : base(resolver)
        {
            _resolver = resolver;
            _turnManager = resolver.Resolve<TurnManager>();
            _model = resolver.Resolve<MyTurnStateModel>();
            _commonModel = resolver.Resolve<InGameCommonModel>();
            _assetLoader = resolver.Resolve<IAddressableAssetLoader>();
            
            _controllerQueue.Add(resolver.Resolve<DrawPhaseController>());
            _controllerQueue.Add(resolver.Resolve<SelectActionPhaseController>());
            _controllerQueue.Add(resolver.Resolve<SelectApplyEffectPhaseController>());
            
            SetEvent();
        }

        private void SetEvent()
        {
            _turnManager.OnChangeTurnAsObservable
                .Subscribe(_ => SetNextState(InGameStateNameConstants.ReflectionTurnStateName))
                .AddTo(compositeDisposable);
        }

        protected override UniTask ExitAsync()
        {
            return UniTask.CompletedTask;
        }

        protected override void ManualUpdate(float deltaTime)
        {
            if (_controllerQueue[_currentPhaseIndex] is InGameTickPhaseControllerBase tickController)
            {
                tickController.ManualUpdate(deltaTime);
            }
        }

        protected override async UniTask EnterAsync()
        {
            using IObjectResolver uiScope = _resolver.CreateScope(builder =>
            {
                builder.Register<StartPlayerTurnDirectionPresenter>(Lifetime.Scoped);
            });

            var prefab = await _assetLoader.InstantiateAssetAsync(MY_TURN_DIRECTION_PREFAB_KEY, CancellationToken.None);
            var presenter = uiScope.Resolve<StartPlayerTurnDirectionPresenter>();
            presenter.Inject(prefab.GetComponent<StartPlayerTurnDirectionView>());
            await presenter.FireActionAsync(MY_TURN_DIRECTION_TEXT);
            presenter.ManualDestroy();
            
            _commonModel.SetIsMyTurn(true);
            SetNextPhase(0);
        }

        private void SetNextPhase(int targetIndex, bool isNextPhase = true)
        {
            _phaseDisposable?.Clear();
            _phaseDisposable?.Dispose();
            _phaseDisposable = new CompositeDisposable();
            
            // コマンドをすべて終了した場合
            if (targetIndex >= _controllerQueue.Count)
            {
                foreach (var controller in _controllerQueue)
                {
                    ((IDisposable)controller).Dispose();
                }
                _turnManager.NotifyTurnResult(_model.CachedNextPosition, _model.CachedTarget);
                return;
            }
            
            _currentPhaseIndex = targetIndex;
            var nextController = _controllerQueue[targetIndex];
            SetSubscribe();

            nextController.Initialize(isNextPhase);
            return;
            
            void SetSubscribe()
            {
                nextController.OnEndAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex + 1))
                    .AddTo(_phaseDisposable);
                
                nextController.OnRedoAsObservable
                    .Subscribe(_ => SetNextPhase(_currentPhaseIndex - 1, false))
                    .AddTo(_phaseDisposable);
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            _phaseDisposable?.Clear();
            _phaseDisposable?.Dispose();
        }
    }
}
