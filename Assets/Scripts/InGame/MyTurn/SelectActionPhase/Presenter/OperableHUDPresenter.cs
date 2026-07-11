using TacticsBoard.InGame.Common;
using VContainer;

namespace InGame.MyTurn.SelectAction.Model
{
    internal sealed class OperableHUDPresenter : HUDPresenterBase
    {
        [Inject]
        public OperableHUDPresenter(IObjectResolver resolver) : base(resolver){}
    }
}