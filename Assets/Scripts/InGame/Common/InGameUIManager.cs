using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TacticsBoard.Common;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame.Common
{
    public sealed class InGameUIManager : IInGameUIManager
    {
        private readonly InGameModalFactory _modalFactory;
        private readonly LifetimeScope _parentScope;
        private readonly IAddressableAssetLoader _loader;

        private readonly Stack<LifetimeScope> _dialogs = new();

        [Inject]
        public InGameUIManager(IObjectResolver resolver)
        {
            _modalFactory = resolver.Resolve<InGameModalFactory>();
            _parentScope = resolver.Resolve<LifetimeScope>();
            _loader = resolver.Resolve<IAddressableAssetLoader>();
        }

        async UniTask IInGameUIManager.OpenDialogAsync(DialogType dialogType, CancellationToken token)
        {
            var parentScope = _dialogs.Count > 0 ? _dialogs.Peek() : _parentScope;
            
            using(LifetimeScope.EnqueueParent(parentScope))
            {
                var instance = await _modalFactory.CreateAsync(dialogType, token);
                if (instance == null)
                {
                    throw new NullReferenceException($"Dialog instance is null. DialogType: {dialogType}");
                }
                
                _dialogs.Push(instance);
            }
        }

        void IInGameUIManager.CloseDialog()
        {
            if (_dialogs.Count > 0)
            {
                var dialog = _dialogs.Pop();
                _loader.ReleaseInstance(dialog.gameObject);
                dialog.Dispose();
            }
        }
    }
}
