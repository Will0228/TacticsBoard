using System.Threading;
using Cysharp.Threading.Tasks;
using Photon.Pun;
using TacticsBoard.Common;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.Common;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class CharacterFactory
    {
        private const string PrefabPath = "GameObject_Character";
        
        private readonly InGameDefaultDataStore _defaultDataStore;
        private readonly IAddressableAssetLoader _loader;
        
        [Inject]
        public CharacterFactory(IObjectResolver resolver)
        {
            _defaultDataStore = resolver.Resolve<InGameDefaultDataStore>();
            _loader = resolver.Resolve<IAddressableAssetLoader>();
        }

        public async UniTask<(string Key, CharacterPresenter Presenter)> CreateAsync(CharacterDetailRoleType roleType, Transform parent, bool isPlayer1, CancellationToken token)
        {
            var instance = await _loader.InstantiateAssetAsync(PrefabPath, token, parent);
            var view = instance.GetComponent<CharacterView>();
            var isMasterClient = PhotonNetwork.IsMasterClient;
            var setting = ((isMasterClient && isPlayer1) || (!isMasterClient && !isPlayer1)) ? 
                _defaultDataStore.Player1CharacterSettings[roleType] : 
                _defaultDataStore.Player2CharacterSettings[roleType];
            var presenter = new CharacterPresenter(view, setting);
            return (setting.Id, presenter);
        }
    }
}