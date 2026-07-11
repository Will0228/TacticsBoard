using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame.Common
{
    public sealed class InGameUIManager : IInGameUIManager
    {
        private readonly InGameModalFactory _modalFactory;
        private readonly LifetimeScope _parentScope;
        
        private readonly Stack<LifetimeScope> _dialogScopes = new();

        [Inject]
        public InGameUIManager(IObjectResolver resolver)
        {
            _modalFactory = resolver.Resolve<InGameModalFactory>();
            _parentScope = resolver.Resolve<LifetimeScope>();
        }

        async UniTask IInGameUIManager.OpenDialog(DialogType dialogType)
        {
            var parentScope = _dialogScopes.Count > 0 ? _dialogScopes.Peek() : _parentScope;
            
            using(LifetimeScope.EnqueueParent(parentScope))
            {
                var instance = await _modalFactory.Create(dialogType);
                if (instance == null)
                {
                    throw new NullReferenceException($"Dialog instance is null. DialogType: {dialogType}");
                }
                
                _dialogScopes.Push(instance);
            }
        }

        void IInGameUIManager.CloseDialog()
        {
            if (_dialogScopes.Count > 0)
            {
                var scopeToClose = _dialogScopes.Pop();
                scopeToClose.Dispose();
            }
        }
    }
}
