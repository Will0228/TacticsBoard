using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.Common
{
    public sealed class UndisposableLifetimeScope : LifetimeScope
    {
        [SerializeField] private DialogRegistry _dialogRegistry;

        public static UndisposableLifetimeScope Instance { get; private set; }
        
        protected override void Awake()
        {
            base.Awake();
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_dialogRegistry);

            builder.Register<IAddressableAssetLoader, AddressableAssetLoader>(Lifetime.Singleton);
        }
    }
}