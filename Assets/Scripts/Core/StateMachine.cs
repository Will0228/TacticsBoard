using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.Core
{
    /// <summary>
    /// インゲームとアウトゲームでそれぞれ用意する
    /// </summary>
    public sealed class StateMachine : ITickable, IStateSwitcher
    {
        private readonly IStateFactory _stateFactory;
        
        private IAsyncState _currentState;
        private ITickableAsyncState _currentTickableState;

        private bool _isEntered;

        [Inject]
        public StateMachine(IObjectResolver resolver)
        {
            _stateFactory = resolver.Resolve<IStateFactory>();
        }
        
        async UniTask IStateSwitcher.ChangeStateAsync(string nextStateName)
        {
            var nextState = _stateFactory.Create(nextStateName);
            
            if (_currentState != null)
            {
                await _currentState.ExitAsync();
                _currentState.Dispose();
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