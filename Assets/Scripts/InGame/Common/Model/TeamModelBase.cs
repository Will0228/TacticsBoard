using System;
using System.Collections.Generic;
using R3;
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

        public bool IsKingDefeated { get; private set; }

        public void SetCharacters(IReadOnlyDictionary<string, CharacterPresenter> characters)
        {
            _characterDict.Clear();
            foreach (var character in characters)
            {
                _characterList.Add(character.Value);
                _characterDict[character.Key] = character.Value;
            }
        }

        public void RemoveCharacter(string characterId)
        {
            if (_characterDict.Remove(characterId, out var character))
            {
                if (character.Role == CharacterRoleType.King)
                {
                   IsKingDefeated = true;
                }
            }
            
            for (int i = 0; i < _characterList.Count; i++)
            {
                if (_characterList[i].Id == characterId)
                {
                    _characterList.RemoveAt(i);
                    break;
                }
            }
        }
    }
}