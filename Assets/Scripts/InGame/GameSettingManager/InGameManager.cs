using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.Common;
using TacticsBoard.InGame.Team;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class InGameManager
    {
        private readonly BoardModel _boardModel;
        private readonly CharacterFactory _characterFactory;
        private readonly InGameFieldObjectSettings _inGameFieldObjectSettings;
        private readonly InGameDefaultDataStore _defaultDataStore;
        private readonly MyTeamModel _myTeamModel;
        private readonly OpponentTeamModel _opponentTeamModel;
        
        [Inject]
        public InGameManager(IObjectResolver resolver)
        {
            _boardModel = resolver.Resolve<BoardModel>();
            _characterFactory = resolver.Resolve<CharacterFactory>();
            _inGameFieldObjectSettings = resolver.Resolve<InGameFieldObjectSettings>();
            _defaultDataStore = resolver.Resolve<InGameDefaultDataStore>();
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            _opponentTeamModel = resolver.Resolve<OpponentTeamModel>();
        }

        public async UniTask InitializeAsync(CancellationToken token)
        {
            var tasks = new List<UniTask>();
            tasks.Add(CreateCharactersAsync());
            tasks.Add(SettingBoardAsync());
            await UniTask.WhenAll(tasks);
            return;

            UniTask SettingBoardAsync()
            {
                _boardModel.SetDefaultData(_defaultDataStore.Player1CharacterSettings.Values, _defaultDataStore.Player2CharacterSettings.Values);
                return UniTask.CompletedTask;
            }

            async UniTask CreateCharactersAsync()
            {
                var roleTypes = System.Enum.GetValues(typeof(CharacterDetailRoleType));
                var actionTasks = new List<UniTask>();
                actionTasks.Add(CommonActionAsync(_myTeamModel, _inGameFieldObjectSettings.MyTeamRoot, true));
                actionTasks.Add(CommonActionAsync(_opponentTeamModel, _inGameFieldObjectSettings.OpponentTeamRoot, false));
                await UniTask.WhenAll(actionTasks);
                return;

                async UniTask CommonActionAsync(TeamModelBase teamModel, Transform parent, bool isPlayer1)
                {
                    var createTasks = new List<UniTask<(string, CharacterPresenter)>>();
                    foreach (var roleType in roleTypes)
                    {
                        if (roleType.Equals(CharacterDetailRoleType.None))
                        {
                            continue;
                        }
                    
                        createTasks.Add(_characterFactory.CreateAsync((CharacterDetailRoleType)roleType, parent, isPlayer1, token));
                    }
                
                    var results = await UniTask.WhenAll(createTasks);
                    var dictionary = results.ToDictionary(pair => pair.Item1, pair => pair.Item2);
                    teamModel.SetCharacters(dictionary);
                }
            }
        }
    }
}