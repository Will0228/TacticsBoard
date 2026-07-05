using TacticsBoard.InGame.Model;
using TacticsBoard.InGame.View;
using VContainer;

namespace TacticsBoard.InGame.Presenter
{
    public sealed class HandCheckScreenPresenter
    {
        private readonly HandCheckScreenModel _model;
        private readonly HandCheckScreenView _view;
        
        [Inject]
        public HandCheckScreenPresenter(IObjectResolver resolver)
        {
            _model = resolver.Resolve<HandCheckScreenModel>();
            _view = resolver.Resolve<HandCheckScreenView>();
        }
        
        public void Display(){}
    }
}