using TacticsBoard.Core;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.Loading;
using VContainer;
using VContainer.Unity;

namespace TacticsBoard.InGame
{
    public sealed class InGameBootstrapper : IInitializable
    {
        private readonly IStateSwitcher _stateSwitcher;
        
        [Inject]
        public InGameBootstrapper(IObjectResolver resolver)
        {
            _stateSwitcher = resolver.Resolve<IStateSwitcher>();
        }
        
        void IInitializable.Initialize()
        {
            _stateSwitcher.ChangeStateAsync(InGameStateNameConstants.LoadingStateName);
        }
    }
}