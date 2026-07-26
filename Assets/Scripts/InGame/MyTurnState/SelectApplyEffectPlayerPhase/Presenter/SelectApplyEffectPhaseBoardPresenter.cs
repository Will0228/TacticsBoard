using MyNamespace;
using TacticsBoard.InGame.Character;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectApplyEffectPhaseBoardPresenter
    {
        private readonly BoardView _boardView;
        
        [Inject]
        public SelectApplyEffectPhaseBoardPresenter(IObjectResolver resolver)
        {
            _boardView = resolver.Resolve<BoardView>();
        }
        
        public void ChangeMaterialType(bool isNormal) => _boardView.ChangeMaterialType(isNormal);

        public void SetMovableGrid(MapStatusType[,] movableStatusMaps)
        {
            _boardView.SetMovableGrid(movableStatusMaps);
        }
    }
}