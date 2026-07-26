using System.Collections.Generic;
using TacticsBoard.InGame.Base;
using UnityEngine;

namespace TacticsBoard.InGame.GameSettingManager
{
    public sealed class InGameDefaultDataStore
    {
        private static readonly float DEFAULT_Y_POSITION = 0.725f;
        private static readonly int DEFAULT_FORWARD_Z_POSITION = 2;
        private static readonly int DEFAULT_MIDDLE_Z_POSITION = 3;
        private static readonly int DEFAULT_BACKWORD_Z_POSITION = 4;
        
        private const string PLAYER1_PREFIX = "P1";
        private const string PLAYER2_PREFIX = "P2";
        
        // 外部から読み取り専用でアクセスできるようにする
        private readonly Dictionary<CharacterDetailRoleType, CharacterDefaultSetting> _player1CharacterSettings = new();
        private readonly Dictionary<CharacterDetailRoleType, CharacterDefaultSetting> _player2CharacterSettings = new();

        public IReadOnlyDictionary<CharacterDetailRoleType, CharacterDefaultSetting> Player1CharacterSettings => _player1CharacterSettings;
        public IReadOnlyDictionary<CharacterDetailRoleType, CharacterDefaultSetting> Player2CharacterSettings => _player2CharacterSettings;

        /// <summary>
        /// 自身のマスタークライアント判定に基づいて初期データをセットする
        /// </summary>
        public void SetDefaultData(bool isMasterClient)
        {
            _player1CharacterSettings.Clear();
            _player2CharacterSettings.Clear();

            // 自分がマスターなら P1 を手前側（負のZ方向）、自分がゲスト（false）なら P2を手前側に配置するなどの調整
            var p1ForwardZ = isMasterClient ? -DEFAULT_FORWARD_Z_POSITION : DEFAULT_FORWARD_Z_POSITION;
            var p1MiddleZ  = isMasterClient ? -DEFAULT_MIDDLE_Z_POSITION : DEFAULT_MIDDLE_Z_POSITION;
            var p1BackZ    = isMasterClient ? -DEFAULT_BACKWORD_Z_POSITION : DEFAULT_BACKWORD_Z_POSITION;

            var p2ForwardZ = isMasterClient ? DEFAULT_FORWARD_Z_POSITION : -DEFAULT_FORWARD_Z_POSITION;
            var p2MiddleZ  = isMasterClient ? DEFAULT_MIDDLE_Z_POSITION : -DEFAULT_MIDDLE_Z_POSITION;
            var p2BackZ    = isMasterClient ? DEFAULT_BACKWORD_Z_POSITION : -DEFAULT_BACKWORD_Z_POSITION;

            var p1IsMyTeam = isMasterClient;

            PopulateDictionary(_player1CharacterSettings, PLAYER1_PREFIX, p1ForwardZ, p1MiddleZ, p1BackZ, p1IsMyTeam);
            PopulateDictionary(_player2CharacterSettings, PLAYER2_PREFIX, p2ForwardZ, p2MiddleZ, p2BackZ, !p1IsMyTeam);
        }

        private void PopulateDictionary(
            Dictionary<CharacterDetailRoleType, CharacterDefaultSetting> dict, 
            string prefix, 
            int forwardZ, 
            int middleZ, 
            int backZ,
            bool p1IsMyTeam)
        {
            // 視点（マスターかゲストか）によってX方向の並び順や配置を反転させる必要がある場合の調整基盤
            var xDir = p1IsMyTeam ? 1 : -1;

            dict.Add(CharacterDetailRoleType.Pawn1, new(CharacterRoleType.Pawn, 1, prefix, new Vector2Int(-4 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn2, new(CharacterRoleType.Pawn, 2, prefix, new Vector2Int(-3 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn3, new(CharacterRoleType.Pawn, 3, prefix, new Vector2Int(-2 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn4, new(CharacterRoleType.Pawn, 4, prefix, new Vector2Int(-1 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn5, new(CharacterRoleType.Pawn, 5, prefix, new Vector2Int(0, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn6, new(CharacterRoleType.Pawn, 6, prefix, new Vector2Int(1 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn7, new(CharacterRoleType.Pawn, 7, prefix, new Vector2Int(2 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn8, new(CharacterRoleType.Pawn, 8, prefix, new Vector2Int(3 * xDir, forwardZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Pawn9, new(CharacterRoleType.Pawn, 9, prefix, new Vector2Int(4 * xDir, forwardZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.Bishop, new(CharacterRoleType.Rook, 1, prefix, new Vector2Int(3 * xDir, middleZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Rook, new(CharacterRoleType.Bishop, 1, prefix, new Vector2Int(-3 * xDir, middleZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.Lance1, new(CharacterRoleType.Lance, 1, prefix, new Vector2Int(-4 * xDir, backZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Lance2, new(CharacterRoleType.Lance, 2, prefix, new Vector2Int(4 * xDir, backZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.Knight1, new(CharacterRoleType.Knight, 1, prefix, new Vector2Int(-3 * xDir, backZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.Knight2, new(CharacterRoleType.Knight, 2, prefix, new Vector2Int(3 * xDir, backZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.SilverGeneral1, new(CharacterRoleType.SilverGeneral, 1, prefix, new Vector2Int(-2 * xDir, backZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.SilverGeneral2, new(CharacterRoleType.SilverGeneral, 2, prefix, new Vector2Int(2 * xDir, backZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.GoldGeneral1, new(CharacterRoleType.GoldGeneral, 1, prefix, new Vector2Int(-1 * xDir, backZ), DEFAULT_Y_POSITION));
            dict.Add(CharacterDetailRoleType.GoldGeneral2, new(CharacterRoleType.GoldGeneral, 2, prefix, new Vector2Int(1 * xDir, backZ), DEFAULT_Y_POSITION));
            
            dict.Add(CharacterDetailRoleType.King, new(CharacterRoleType.King, 1, prefix, new Vector2Int(0, backZ), DEFAULT_Y_POSITION));
        }
    }
}