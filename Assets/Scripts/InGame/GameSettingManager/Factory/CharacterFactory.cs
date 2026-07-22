using Cysharp.Threading.Tasks;
using TacticsBoard.Common;
using TacticsBoard.InGame.Character;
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

        public async UniTask<(string Key, CharacterPresenter Presenter)> CreateAsync(CharacterDetailRoleType roleType, Transform parent, bool isMyTeam)
        {
            var instance = await _loader.InstantiateAssetAsync(PrefabPath, parent);
            var view = instance.GetComponent<CharacterView>();
            var setting = isMyTeam ? _defaultDataStore.MyCharacterSettings[roleType] : _defaultDataStore.OpponentCharacterSettings[roleType];
            var presenter = new CharacterPresenter(view, setting);
            return (setting.Id, presenter);
        }
    }
}