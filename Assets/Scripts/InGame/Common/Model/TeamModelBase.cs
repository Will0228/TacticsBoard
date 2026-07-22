using System.Collections.Generic;
using TacticsBoard.InGame.Character;

namespace TacticsBoard.InGame.GameSettingManager
{
    public abstract class TeamModelBase
    {
        private readonly List<CharacterPresenter> _characterList = new();
        public IReadOnlyList<CharacterPresenter> CharacterList => _characterList;
        public int CharacterCount => _characterList.Count;
        
        private readonly Dictionary<string, CharacterPresenter> _characterDict = new();
        public IReadOnlyDictionary<string, CharacterPresenter> CharacterDict => _characterDict;

        public void SetCharacters(IReadOnlyDictionary<string, CharacterPresenter> characters)
        {
            _characterDict.Clear();
            foreach (var character in characters)
            {
                _characterList.Add(character.Value);
                _characterDict[character.Key] = character.Value;
            }
        }
    }
}