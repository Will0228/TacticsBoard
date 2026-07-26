using System.Threading;
using Cysharp.Threading.Tasks;
using TacticsBoard.Common;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class InGameModalFactory
    {
        private readonly DialogRegistry _dialogRegistry;
        private readonly IAddressableAssetLoader _loader;
        
        [Inject]
        public InGameModalFactory(IObjectResolver resolver)
        {
            _dialogRegistry = resolver.Resolve<DialogRegistry>();
            _loader = resolver.Resolve<IAddressableAssetLoader>();
        }
        
        public async UniTask<ModalLifetimeScopeBase> CreateAsync(DialogType dialogType, CancellationToken token)
        {
            var addressableKey = _dialogRegistry.GetCache()[dialogType];
            if (!string.IsNullOrEmpty(addressableKey))
            {
                var prefab = await _loader.InstantiateAssetAsync(addressableKey, token);
                return prefab.GetComponent<ModalLifetimeScopeBase>();
            }

            return null;
        }
    }
}