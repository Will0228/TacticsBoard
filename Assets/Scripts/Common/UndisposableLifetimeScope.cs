using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.Common
{
    public sealed class UndisposableLifetimeScope : LifetimeScope
    {
        [SerializeField] private DialogRegistry _dialogRegistry;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_dialogRegistry);
        }
    }
}