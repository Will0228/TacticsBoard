using Cysharp.Threading.Tasks;
using InGame.MyTurn.DrawPhase;
using TacticsBoard.Common;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.Model;
using TacticsBoard.InGame.MyTurn;
using TacticsBoard.InGame.Presenter;
using TacticsBoard.InGame.View;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame
{
    public class InGameLifetimeScope : LifetimeScope
    {
        [FormerlySerializedAs("overviewView")]
        [Header("ドローフェーズ")]
        
        [Header("アクション選択")]
        [Header("トップ画面")]
        [SerializeField] private HUDView hudView;
        [Header("手札確認")] 
        [SerializeField] private HandCheckScreenView _handCheckView;

        protected override void Awake()
        {
            base.Awake();
            ExecuteAsync().Forget();

            async UniTask ExecuteAsync()
            {
                await UniTask.WaitUntil(() => UndisposableLifetimeScope.Instance != null);
                parentReference.Object = UndisposableLifetimeScope.Instance;
            }
        }
        
        protected override void Configure(IContainerBuilder builder)
        {
            #region ドローフェーズ

            builder.Register<DrawPhaseController>(Lifetime.Singleton);

            #endregion

            #region アクション選択

            builder.Register<SelectActionPhaseController>(Lifetime.Singleton);
            
            // Overview
            builder.RegisterComponent(hudView);
            builder.Register<OnlyCheckHUDPresenter>(Lifetime.Singleton);
            builder.Register<HUDModel>(Lifetime.Singleton);
            
            // HandCheck
            builder.RegisterComponent(_handCheckView);
            builder.Register<HandCheckScreenPresenter>(Lifetime.Singleton);
            builder.Register<HandCheckScreenModel>(Lifetime.Singleton);

            #endregion

            #region 共通

            builder.Register<IInGameUIManager, InGameUIManager>(Lifetime.Singleton);

            #endregion
        }
    }
}
