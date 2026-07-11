using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class OnlyCheckHUDPresenter : HUDPresenterBase
    {
        [Inject]
        public OnlyCheckHUDPresenter(IObjectResolver resolver, HUDModel model, HUDView view) : base(resolver){}
    }
}