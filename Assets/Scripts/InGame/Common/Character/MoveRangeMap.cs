using System;
using System.Collections.Generic;

namespace TacticsBoard.InGame.Character
{
    [Flags]
    public enum MapStatusType
    {
        None = 0,
        // 移動不可
        Immovable = 1 << 0,
        // 移動可能
        Movable = 1 << 1,
        // 味方がいる
        ExistAlly = 1 << 2,
        // 敵がいる
        ExistEnemy = 1 << 3,
        // 自分がいる
        OwnTerritory = 1 << 4,
    }
    
    public sealed class MoveRangeMap
    {
        private readonly MapStatusType[,] _cache = new MapStatusType[11, 11];

        public MapStatusType[,] GetCache() => _cache;

        /// <remarks>
        /// CPUの計算コストを考慮して別のやり方を採用するのも検討したい
        /// </remarks>
        public void Reset(string[,] boardCharacterIds, IReadOnlyDictionary<string, CharacterPresenter> myTeamCharacters, IReadOnlyDictionary<string, CharacterPresenter> opponentTeamCharacters)
        {
            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    // 一旦移動できない場所として上書き
                    _cache[i, j] = MapStatusType.Immovable;

                    var id = boardCharacterIds[i, j];
                    if (!string.IsNullOrEmpty(id))
                    {
                        _cache[i, j] |= myTeamCharacters.ContainsKey(id) ? MapStatusType.ExistAlly : MapStatusType.ExistEnemy;
                    }
                }
            }
        }

        public void OverrideOwnTerritory(int x, int y)
        {
            _cache[y, x] = MapStatusType.OwnTerritory | MapStatusType.Immovable;
        }
    
        /// <summary>
        /// キャラクターのStrategyによって移動できる場所が更新されるときにのみ呼ばれるのを想定している
        /// Strategyからはマップのどこに何があるかという情報はないためこのクラスでEnum変換対応を行う
        /// </summary>
        public void UpdateMovableArea(int x, int y)
        {
            if (_cache[y, x] == MapStatusType.None || (_cache[y, x] & MapStatusType.ExistAlly) != 0)
            {
                return;
            }
            
            
            if ((_cache[y, x] & MapStatusType.ExistEnemy) != 0)
            {
                _cache[y, x] = MapStatusType.Movable;
                _cache[y, x] |= MapStatusType.ExistEnemy;
            }
            else if ((_cache[y, x] & MapStatusType.Immovable) != 0)
            {
                _cache[y, x] = MapStatusType.Movable;
            }
            
            // 上記以外の条件では移動できるという状態にはならない
        }

        public (int x, int y) GetOwnTerritoryPosition()
        {
            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 10; j++)
                {
                    if ((_cache[i, j] & MapStatusType.OwnTerritory) != 0)
                    {
                        return (i, j);
                    }
                }
            }
            
            throw new Exception("Cannot get own territory position");
        }
    }
}