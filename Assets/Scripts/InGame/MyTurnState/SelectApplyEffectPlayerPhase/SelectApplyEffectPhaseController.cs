using R3;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.Team;
using VContainer;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectApplyEffectPhaseController : InGameTickPhaseControllerBase
    {
        private readonly SelectApplyEffectPhaseBoardPresenter _boardPresenter;
        private readonly SelectApplyEffectPhaseNavigationPresenter _navigationPresenter;
        private readonly MyTeamModel  _myTeamModel;
        private readonly BoardModel _boardModel;
        private readonly BoardTapHandler _boardTapHandler;
        private readonly ExecuteActionModel _executeActionPhaseModel;
        private readonly MyTurnStateModel _myTurnStateModel;
        
        [Inject]
        public SelectApplyEffectPhaseController(IObjectResolver resolver)
        {
            _boardPresenter = resolver.Resolve<SelectApplyEffectPhaseBoardPresenter>();
            _navigationPresenter = resolver.Resolve<SelectApplyEffectPhaseNavigationPresenter>();
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            _boardModel = resolver.Resolve<BoardModel>();
            _boardTapHandler = resolver.Resolve<BoardTapHandler>();
            _executeActionPhaseModel = resolver.Resolve<ExecuteActionModel>();
            _myTurnStateModel = resolver.Resolve<MyTurnStateModel>();
            
            Bind();
            SetEvent();
        }
        
        public override void Initialize(bool isFirstTransition)
        {
            _navigationPresenter.InitializedByState();
            _navigationPresenter.SetActive(true);
            _boardPresenter.ChangeMaterialType(false);
            ReflectionMovableArea();
        }

        public override void ManualUpdate(float deltaTime)
        {
            _boardTapHandler.ManualUpdate(deltaTime);
        }

        private void Bind()
        {
            OnEndAsObservable
                .Subscribe(_ => _boardPresenter.ChangeMaterialType(true))
                .AddTo(disposable);
        }

        private void SetEvent()
        {
            _navigationPresenter.OnClickChangeTargetLeftButtonAsObservable()
                .Merge(_navigationPresenter.OnClickChangeTargetRightButtonAsObservable())
                .Subscribe(OnClickedChangeTargetButton)
                .AddTo(disposable);
            
            _boardTapHandler.OnGridTappedAsObservable()
                .Subscribe(position =>
                {
                    _myTurnStateModel.SetData(position, _myTeamModel.CharacterList[_navigationPresenter.CurrentSelectedCharacterIndex]);
                    onEndSubject.OnNext(Unit.Default);
                })
                .AddTo(disposable);
        }

        private void OnClickedChangeTargetButton(int fluctuationValue)
        {
            SaveNextCharacterIndex();
            ReflectionMovableArea();
            return;
            
            // 次に選ぶキャラクターのインデックスを決定
            void SaveNextCharacterIndex()
            {
                var nextCharacterIndex = _navigationPresenter.CurrentSelectedCharacterIndex + fluctuationValue;
                if (nextCharacterIndex >= _myTeamModel.CharacterCount)
                {
                    nextCharacterIndex = 0;
                }
                else if (nextCharacterIndex < 0)
                {
                    nextCharacterIndex = _myTeamModel.CharacterCount - 1;
                }
                _navigationPresenter.ChangeSelectedCharacterIndex(nextCharacterIndex);
            }
        }

        private void ReflectionMovableArea()
        {
            var setMap = GetSettingMoveRangeMap();
            var targetCharacter = _myTeamModel.CharacterList[_navigationPresenter.CurrentSelectedCharacterIndex];
            targetCharacter.GetStrategy.CalculateMovableRange(setMap);
            _boardPresenter.SetMovableGrid(_boardModel.Map.GetCache());
            return;

            MoveRangeMap GetSettingMoveRangeMap()
            {
                var targetCharacterId = _myTeamModel.CharacterList[_navigationPresenter.CurrentSelectedCharacterIndex].Id;
                var (x, y) = _boardModel.GetTargetPosition(targetCharacterId);
                _boardModel.ResetMoveRangeMap();
                return _boardModel.GetMoveCharacterSetMap(x, y);
            }
        }
    }
}