using ObservableCollections;
using R3;
using TacticsBoard.InGame.Team;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectApplyEffectPhaseNavigationPresenter
    {
        private readonly SelectApplyEffectPhaseNavigationView _view;
        private readonly SelectApplyEffectPhaseNavigationModel _model;
        private readonly MyTeamModel _myTeamModel;
        
        public int CurrentSelectedCharacterIndex => _model.CurrentSelectedCharacterIndex;
        
        public Observable<Unit> OnBackButtonClickedAsObservable() => _view.OnClickBackButtonAsObservable();
        public Observable<int> OnClickChangeTargetLeftButtonAsObservable() => _view.OnClickChangeTargetLeftButtonAsObservable();
        public Observable<int> OnClickChangeTargetRightButtonAsObservable() => _view.OnClickChangeTargetRightButtonAsObservable();
        
        [Inject]
        public SelectApplyEffectPhaseNavigationPresenter(IObjectResolver resolver)
        {
            _view = resolver.Resolve<SelectApplyEffectPhaseNavigationView>();
            _model = resolver.Resolve<SelectApplyEffectPhaseNavigationModel>();
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            Bind();
        }

        private void Bind()
        {
            
        }

        public void InitializedByState() => _model.ChangeSelectedCharacterIndex(0);
        
        public void ChangeSelectedCharacterIndex(int index) => _model.ChangeSelectedCharacterIndex(index);
        
        public void SetActive(bool isActive) => _view.SetActive(isActive);
    }
}