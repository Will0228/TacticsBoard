using TacticsBoard.Core;
using TacticsBoard.InGame.Loading;
using TacticsBoard.InGame.MyTurn;
using TacticsBoard.InGame.OpponentTurn;
using TacticsBoard.InGame.ReflectionTurn;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class InGameStateFactory : IStateFactory
    {
        private readonly IObjectResolver _resolver;
        
        [Inject]
        public InGameStateFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }
        
        IAsyncState IStateFactory.Create(string stateName)
        {
            return stateName switch
            {
                InGameStateNameConstants.LoadingStateName => _resolver.Resolve<LoadingState>(),
                InGameStateNameConstants.MyTurnStateName => _resolver.Resolve<MyTurnState>(),
                InGameStateNameConstants.OpponentTurnStateName => _resolver.Resolve<OpponentTurnState>(),
                InGameStateNameConstants.ReflectionTurnStateName => _resolver.Resolve<ReflectionTurnState>(),
                _ => throw new System.ArgumentException($"Invalid state name: {stateName}")
            };
        }
    }
}