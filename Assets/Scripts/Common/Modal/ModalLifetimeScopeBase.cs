using System;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.Common
{
    public abstract class ModalLifetimeScopeBase : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            if (!TryGetComponent<CommonModalView>(out var commonModalView))
            {
                throw new NullReferenceException("commonModalView view is required.");
            }
            
            base.Configure(builder);
            
            builder.RegisterComponent(commonModalView);
        }
    }
}