using R3;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public sealed class UsedCardModalPresenter
    {
        private readonly UsedCardModalView _view;
        private readonly UsedCardModalModel _model;
        
        [Inject]
        public UsedCardModalPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<UsedCardModalView>();
            _model = resolver.Resolve<UsedCardModalModel>();
        }
    }
}