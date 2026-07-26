using TacticsBoard.InGame.Base;
using UnityEngine;

namespace TacticsBoard.InGame.Character
{
    public sealed class CharacterPresenter
    {
        private readonly CharacterView _view;
        private readonly CharacterModel _model;
        
        public ICharacterStrategy GetStrategy => _model.Strategy;
        public CharacterRoleType Role => _model.Role;
        public string Id => _model.Id;
        
        public CharacterPresenter(CharacterView view, CharacterDefaultSetting defaultSetting)
        {
            _view = view;
            _model = new CharacterModel(defaultSetting, MappingStrategy(defaultSetting.Role));
            
            _view.SetDefaultPosition(defaultSetting.Position, defaultSetting.YPosition);
        }
        
        public void ChangePosition(Vector2Int position) => _view.ChangePosition(position);
        
        private ICharacterStrategy MappingStrategy(CharacterRoleType role)
        {
            return role switch
            {
                CharacterRoleType.Pawn => new PawnStrategy(),
                CharacterRoleType.Lance => new LanceStrategy(),
                CharacterRoleType.Knight => new KnightStrategy(),
                CharacterRoleType.SilverGeneral => new SilverGeneralStrategy(),
                CharacterRoleType.GoldGeneral => new GoldGeneralStrategy(),
                CharacterRoleType.Bishop => new BishopStategy(),
                CharacterRoleType.Rook => new RookStrategy(),
                CharacterRoleType.King => new KingStrategy(),
            };
        }
    }
}