using TacticsBoard.InGame.Base;

namespace TacticsBoard.InGame.Character
{
    public sealed class CharacterModel
    {
        public string Id { get; private set; }
        public CharacterRoleType Role { get; private set; }
        public ICharacterStrategy Strategy { get; private set; }

        public CharacterModel(CharacterDefaultSetting defaultSetting, ICharacterStrategy strategy)
        {
            Id = defaultSetting.Id;
            Role = defaultSetting.Role;
            Strategy = strategy;
        }
    }
}