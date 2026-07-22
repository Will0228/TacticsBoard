using TacticsBoard.InGame.Base;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class ExecuteActionPhaseController : InGamePhaseControllerBase
    {
        private readonly ExecuteActionPhasePresenter _presenter;

        [Inject]
        public ExecuteActionPhaseController(IObjectResolver resolver)
        {
            _presenter = resolver.Resolve<ExecuteActionPhasePresenter>();
        }
        
        public override void Initialize(bool isFirstTransition)
        {
            _presenter.MoveCharacter();
        }
    }
}