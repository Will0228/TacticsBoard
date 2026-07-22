using System;
using System.Collections.Generic;
using TacticsBoard.InGame.Base;
using UnityEngine;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class InGameDefaultDataStore
    {
        private static float DEFAULT_Y_POSITION = 0.725f;
        private static int DEFAULT_FORWARD_Z_POSITION = 2;
        private static int DEFAULT_MIDDLE_Z_POSITION = 3;
        private static int DEFAULT_BACKWORD_Z_POSITION = 4;
        
        private readonly Dictionary<CharacterDetailRoleType, CharacterDefaultSetting> _myCharacterSettings = new()
        {
            { CharacterDetailRoleType.Pawn1, new(CharacterRoleType.Pawn, new Vector2Int(-4, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn2, new(CharacterRoleType.Pawn, new Vector2Int(-3, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn3, new(CharacterRoleType.Pawn, new Vector2Int(-2, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn4, new(CharacterRoleType.Pawn, new Vector2Int(-1, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn5, new(CharacterRoleType.Pawn, new Vector2Int(0, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn6, new(CharacterRoleType.Pawn, new Vector2Int(1, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn7, new(CharacterRoleType.Pawn, new Vector2Int(2, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn8, new(CharacterRoleType.Pawn, new Vector2Int(3, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn9, new(CharacterRoleType.Pawn, new Vector2Int(4, -DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Bishop, new(CharacterRoleType.Rook, new Vector2Int(-3, -DEFAULT_MIDDLE_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Rook, new(CharacterRoleType.Bishop, new Vector2Int(3, -DEFAULT_MIDDLE_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Lance1, new(CharacterRoleType.Lance, new Vector2Int(-4, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Lance2, new(CharacterRoleType.Lance, new Vector2Int(4, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Knight1, new(CharacterRoleType.Knight, new Vector2Int(-3, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Knight2, new(CharacterRoleType.Knight, new Vector2Int(3, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.SilverGeneral1, new(CharacterRoleType.SilverGeneral, new Vector2Int(-2, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.SilverGeneral2, new(CharacterRoleType.SilverGeneral, new Vector2Int(2, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.GoldGeneral1, new(CharacterRoleType.GoldGeneral, new Vector2Int(-1, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.GoldGeneral2, new(CharacterRoleType.GoldGeneral, new Vector2Int(1, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.King, new(CharacterRoleType.King, new Vector2Int(0, -DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
        };
        
        private readonly Dictionary<CharacterDetailRoleType, CharacterDefaultSetting> _opponentCharacterSettings = new()
        {
            { CharacterDetailRoleType.Pawn1, new(CharacterRoleType.Pawn, new Vector2Int(4, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn2, new(CharacterRoleType.Pawn, new Vector2Int(3, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn3, new(CharacterRoleType.Pawn, new Vector2Int(2, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn4, new(CharacterRoleType.Pawn, new Vector2Int(1, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn5, new(CharacterRoleType.Pawn, new Vector2Int(0, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn6, new(CharacterRoleType.Pawn, new Vector2Int(-1, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn7, new(CharacterRoleType.Pawn, new Vector2Int(-2, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn8, new(CharacterRoleType.Pawn, new Vector2Int(-3, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Pawn9, new(CharacterRoleType.Pawn, new Vector2Int(-4, DEFAULT_FORWARD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Bishop, new(CharacterRoleType.Rook, new Vector2Int(3, DEFAULT_MIDDLE_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Rook, new(CharacterRoleType.Bishop, new Vector2Int(-3, DEFAULT_MIDDLE_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Lance1, new(CharacterRoleType.Lance, new Vector2Int(4, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Lance2, new(CharacterRoleType.Lance, new Vector2Int(-4, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.Knight1, new(CharacterRoleType.Knight, new Vector2Int(3, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.Knight2, new(CharacterRoleType.Knight, new Vector2Int(-3, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.SilverGeneral1, new(CharacterRoleType.SilverGeneral, new Vector2Int(2, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.SilverGeneral2, new(CharacterRoleType.SilverGeneral, new Vector2Int(-2, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.GoldGeneral1, new(CharacterRoleType.GoldGeneral, new Vector2Int(1, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            { CharacterDetailRoleType.GoldGeneral2, new(CharacterRoleType.GoldGeneral, new Vector2Int(-1, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
            
            { CharacterDetailRoleType.King, new(CharacterRoleType.King, new Vector2Int(0, DEFAULT_BACKWORD_Z_POSITION), DEFAULT_Y_POSITION) },
        };

        public IReadOnlyDictionary<CharacterDetailRoleType, CharacterDefaultSetting> MyCharacterSettings => _myCharacterSettings;
        public IReadOnlyDictionary<CharacterDetailRoleType, CharacterDefaultSetting> OpponentCharacterSettings => _opponentCharacterSettings;
    }
}