using Cysharp.Threading.Tasks;
using TacticsBoard.Common;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class InGameModalFactory
    {
        private readonly DialogRegistry _dialogRegistry;
        
        [Inject]
        public InGameModalFactory(IObjectResolver resolver)
        {
            _dialogRegistry = resolver.Resolve<DialogRegistry>();
        }
        
        
        public async UniTask<ModalBase> Create(DialogType dialogType)
        {
            var addressableKey = _dialogRegistry.GetCache()[dialogType];
            if (string.IsNullOrEmpty(addressableKey))
            {
                var handle = Addressables.LoadAssetAsync<GameObject>(addressableKey);
                await handle.Task;
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Instantia
                }
            }
            return
        }
    }
}