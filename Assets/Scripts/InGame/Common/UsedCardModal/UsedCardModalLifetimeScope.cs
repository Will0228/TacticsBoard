using System;
using TacticsBoard.Common;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame.Common
{
    public sealed class UsedCardModalLifetimeScope : ModalLifetimeScopeBase
    {
        protected override void Configure(IContainerBuilder builder)
        {
            if (!gameObject.TryGetComponent<UsedCardModalView>(out var view))
            {
                throw new NullReferenceException("UsedCardModal view is required.");
            }

            base.Configure(builder);
            
            builder.RegisterEntryPoint<UsedCardModalController>();
            builder.Register<UsedCardModalPresenter>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.Register<UsedCardModalModel>(Lifetime.Singleton);
        }
    }
}