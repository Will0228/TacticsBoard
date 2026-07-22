using System;
using Cysharp.Threading.Tasks;
using R3;
using VContainer;

namespace TacticsBoard.Core
{
    public abstract class StateBase : IAsyncState
    {
        private readonly IStateSwitcher _stateSwitcher;
        
        protected readonly CompositeDisposable compositeDisposable = new();

        [Inject]
        public StateBase(IObjectResolver resolver)
        {
            _stateSwitcher = resolver.Resolve<IStateSwitcher>();
        }
        
        UniTask IAsyncState.EnterAsync() => EnterAsync();
        protected abstract UniTask EnterAsync();

        UniTask IAsyncState.ExitAsync() => ExitAsync();
        protected abstract UniTask ExitAsync();

        protected void SetNextState(string nextStateName)
        {
            Dispose();
            _stateSwitcher.ChangeStateAsync(nextStateName);
        }
        
        public virtual void Dispose()
        {
            compositeDisposable.Dispose();
        }
    }
}