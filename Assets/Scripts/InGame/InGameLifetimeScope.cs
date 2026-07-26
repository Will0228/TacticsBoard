using Cysharp.Threading.Tasks;
using InGame.MyTurn.DrawPhase;
using MyNamespace;
using TacticsBoard.Common;
using TacticsBoard.Core;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.GameSettingManager;
using TacticsBoard.InGame.Loading;
using TacticsBoard.InGame.MyTurn;
using TacticsBoard.InGame.OpponentTurn;
using TacticsBoard.InGame.ReflectionTurn;
using TacticsBoard.InGame.Result;
using TacticsBoard.InGame.Team;
using TacticsBoard.InGame.Utility;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame
{
    public sealed class InGameLifetimeScope : LifetimeScope
    {
        [SerializeField] private InGameFieldObjectSettings _inGameFieldObjectSettings;
        [SerializeField] private BoardView _boardView;
        [SerializeField] private BoardTapHandler _boardTapHandler;
         
        [SerializeField] private LoadingView _loadingView;
        [SerializeField] private HUDView _hudView;
        [SerializeField] private SelectApplyEffectPhaseNavigationView _selectApplyEffectPhaseNavigationView;
        
        [SerializeField] private PhotonConnector _photonConnector;
        [SerializeField] private TurnManager _turnManager;
        
        [Header("ドローフェーズ")]
        
        [Header("アクション選択")]
        
        [Header("実行フェーズ")]
        [SerializeField] private ExecuteActionView _executeActionPhaseView;

        private bool _initialized;

        protected override void Awake()
        {
            ExecuteAsync().Forget();

            async UniTask ExecuteAsync()
            {
                await UniTask.WaitUntil(() => UndisposableLifetimeScope.Instance != null);
                parentReference.Object = UndisposableLifetimeScope.Instance;
                base.Awake();
            }
        }
        
        protected override void Configure(IContainerBuilder builder)
        {
            base.Configure(builder);
            
            builder.RegisterEntryPoint<InGameBootstrapper>();
            
            builder.Register<MyTurnState>(Lifetime.Transient);
            builder.Register<OpponentTurnState>(Lifetime.Transient);
            builder.Register<ReflectionTurnState>(Lifetime.Transient);
            builder.Register<GameResultState>(Lifetime.Transient);
            
            builder.Register<MyTurnStateModel>(Lifetime.Singleton);
            
            #region ドローフェーズ

            builder.Register<DrawPhaseController>(Lifetime.Transient);

            #endregion

            #region アクション選択

            builder.Register<SelectActionPhaseController>(Lifetime.Transient);
            
            // HandCheck
            // builder.RegisterComponent(_handCheckView);
            // builder.Register<HandCheckScreenPresenter>(Lifetime.Singleton);
            // builder.Register<HandCheckScreenModel>(Lifetime.Singleton);

            #endregion

            #region 効果適用選択

            builder.Register<SelectApplyEffectPhaseController>(Lifetime.Transient);

            builder.Register<SelectApplyEffectPhaseNavigationPresenter>(Lifetime.Singleton);
            builder.RegisterComponent(_selectApplyEffectPhaseNavigationView);
            builder.Register<SelectApplyEffectPhaseNavigationModel>(Lifetime.Singleton);
            
            builder.Register<SelectApplyEffectPhaseBoardPresenter>(Lifetime.Singleton);

            #endregion

            #region 実行フェーズ

            builder.Register<ExecuteActionPresenter>(Lifetime.Singleton);
            builder.Register<ExecuteActionModel>(Lifetime.Singleton);
            builder.RegisterComponent(_executeActionPhaseView);

            #endregion

            #region 共通
            
            builder.Register<InGameManager>(Lifetime.Singleton);
            builder.RegisterComponent(_inGameFieldObjectSettings);
            
            builder.RegisterComponent(_boardView);
            builder.RegisterComponent(_boardTapHandler);

            builder.Register<InGameCommonModel>(Lifetime.Singleton);
            builder.Register<BoardModel>(Lifetime.Singleton);
            builder.Register<MyTeamModel>(Lifetime.Singleton);
            builder.Register<OpponentTeamModel>(Lifetime.Singleton);
            
            builder.RegisterComponent(_photonConnector);
            builder.RegisterComponent(_turnManager);

            builder.Register<LoadingState>(Lifetime.Transient);
            builder.Register<LoadingPresenter>(Lifetime.Singleton);
            builder.RegisterComponent(_loadingView);
            
            builder.RegisterComponent(_hudView);
            builder.Register<HUDPresenter>(Lifetime.Singleton);
            builder.Register<HUDModel>(Lifetime.Singleton);
            
            builder.Register<IInGameUIManager, InGameUIManager>(Lifetime.Singleton);
            builder.RegisterEntryPoint<StateMachine>();
            // builder.Register<IStateSwitcher, StateMachine>(Lifetime.Singleton);
            builder.Register<IStateFactory, InGameStateFactory>(Lifetime.Singleton);
            builder.Register<InGameModalFactory>(Lifetime.Singleton);
            builder.Register<CharacterFactory>(Lifetime.Singleton);

            builder.Register<InGameDefaultDataStore>(Lifetime.Singleton);

            builder.Register<OnlinePositionAdjustUtility>(Lifetime.Singleton);

            #endregion
        }
    }
}
