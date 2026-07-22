using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using VContainer;

namespace TacticsBoard.Core
{
    public abstract class TickableStateBase : ITickableAsyncState
    {
        private readonly IStateSwitcher _stateSwitcher;
        
        protected readonly CompositeDisposable compositeDisposable = new();

        [Inject]
        public TickableStateBase(IObjectResolver resolver)
        {
            _stateSwitcher = resolver.Resolve<IStateSwitcher>();
        }
        
        UniTask IAsyncState.EnterAsync() => EnterAsync();
        protected abstract UniTask EnterAsync();

        UniTask IAsyncState.ExitAsync() => ExitAsync();
        protected abstract UniTask ExitAsync();
        
        void ITickableAsyncState.ManualUpdate() => ManualUpdate(Time.deltaTime);
        protected abstract void ManualUpdate(float deltaTime);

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