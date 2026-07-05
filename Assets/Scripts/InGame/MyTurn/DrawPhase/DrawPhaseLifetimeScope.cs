using TacticsBoard.InGame.MyTurn.DrawPhase;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class DrawPhaseLifetimeScope : LifetimeScope
{
    [SerializeField] private DrawPhaseView _view;
    
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(_view);
        builder.Register<DrawPhasePresenter>(Lifetime.Singleton);
        builder.Register<DrawPhaseModel>(Lifetime.Singleton);
    }
}
