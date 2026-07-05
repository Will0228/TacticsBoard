using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace TacticsBoard.Core
{
    public sealed class StateMachine : ITickable
    {
        private IAsyncState _currentState;
        private ITickableAsyncState _currentTickableState;

        private bool _isEntered;
        
        public async UniTask ChangeStateAsync(IAsyncState nextState)
        {
            if (_currentState != null)
            {
                await _currentState.ExitAsync();
            }
            
            _isEntered = false;

            _currentState = nextState;
            _currentTickableState = nextState as ITickableAsyncState;

            if (_currentState != null)
            {
                await _currentState.EnterAsync();
                _isEntered = true;
            }
        }

        void ITickable.Tick()
        {
            if (_isEntered)
            {
                _currentTickableState?.ManualUpdate();
            }
        }
    }
}