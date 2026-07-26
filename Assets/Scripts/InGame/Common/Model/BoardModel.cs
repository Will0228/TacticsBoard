using System;
using System.Collections.Generic;
using TacticsBoard.InGame.Base;
using TacticsBoard.InGame.Character;
using TacticsBoard.InGame.GameSettingManager;
using TacticsBoard.InGame.Team;
using UnityEngine;
using VContainer;

namespace TacticsBoard.InGame.Common
{
    public struct CharacterData
    {
        public string Id { get; init; }
        public CharacterRoleType Role { get; init; }
        public bool IsMyTeam { get; init; }
    }
    
    public sealed class BoardModel
    {
        private const int RANGE = 9;
        public int Range => RANGE;
        
        private readonly MyTeamModel _myTeamModel;
        private readonly OpponentTeamModel _opponentTeamModel;
        
        // 0, 10は盤面の外を意味しています
        public string[,] BoardCharacterIds { get; private set; } = new string[RANGE + 2, RANGE + 2];
        public MoveRangeMap Map { get; private set; } = new();

        [Inject]
        public BoardModel(IObjectResolver resolver)
        {
            _myTeamModel = resolver.Resolve<MyTeamModel>();
            _opponentTeamModel = resolver.Resolve<OpponentTeamModel>();
        }

        public void SetDefaultData(IEnumerable<CharacterDefaultSetting> myCharacterSettings, IEnumerable<CharacterDefaultSetting> opponentCharacterSettings)
        {
            foreach (var myCharacterSetting in myCharacterSettings)
            {
                Allocation(myCharacterSetting);
            }

            foreach (var opponentCharacterSetting in opponentCharacterSettings)
            {
                Allocation(opponentCharacterSetting);
            }

            return;

            void Allocation(CharacterDefaultSetting setting)
            {
                BoardCharacterIds[setting.Position.y + 5, setting.Position.x + 5] = setting.Id;
            }
        }

        public (bool isMyTeamKingDefeated, bool isOpponentTeamKingDefeated) UpdatePosition(string characterId, Vector2Int position)
        {
            var x = position.x + 5;
            var y = position.y + 5;
            for (int i = 1; i < BoardCharacterIds.GetLength(1) - 1; i++)
            {
                for (int j = 1; j < BoardCharacterIds.GetLength(0) - 1; j++)
                {
                    // 動かそうとしているキャラクターの現在位置であれば空にする
                    if (BoardCharacterIds[i, j] == characterId)
                    {
                        BoardCharacterIds[i, j] = string.Empty;
                    }

                    // 移動後の位置
                    if (i == y && j == x)
                    {
                        // もし移動後の位置にどちらかのキャラクターがいれば
                        // 引数で渡されるcharacterIdは自分, 相手の両方を考慮する必要があるため両チームのチェックを行う
                        if (!string.IsNullOrEmpty(BoardCharacterIds[i, j]))
                        {
                            _opponentTeamModel.RemoveCharacter(BoardCharacterIds[i, j]);
                            _myTeamModel.RemoveCharacter(BoardCharacterIds[i, j]);
                        }
                        
                        BoardCharacterIds[i, j] = characterId;
                    }
                }
            }
            
            return(_myTeamModel.IsKingDefeated, _opponentTeamModel.IsKingDefeated);
        }

        public (int x, int y) GetTargetPosition(string characterId)
        {
            for (int i = 1; i < BoardCharacterIds.GetLength(1) - 1; i++)
            {
                for (int j = 1; j < BoardCharacterIds.GetLength(0) - 1; j++)
                {
                    if (BoardCharacterIds[i, j] == characterId)
                    {
                        return (j, i);
                    }
                }
            }
            
            throw new ArgumentOutOfRangeException($"{characterId} が 現在盤面上に管理されていません");
        }

        public void ResetMoveRangeMap() => Map.Reset(BoardCharacterIds, _myTeamModel.CharacterDict, _opponentTeamModel.CharacterDict);

        /// <summary>
        /// 選択したキャラクター情報をセットしたデータを渡す
        /// </summary>
        public MoveRangeMap GetMoveCharacterSetMap(int x, int y)
        {
            Map.OverrideOwnTerritory(x, y);
            return Map;
        }
    }
}