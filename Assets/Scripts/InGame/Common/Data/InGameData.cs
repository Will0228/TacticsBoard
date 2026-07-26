using System;
using UnityEngine;

namespace TacticsBoard.InGame.Base
{
    public struct CharacterDefaultSetting
    {
        public string Id { get; }
        public CharacterRoleType Role { get; }
        public Vector2Int Position { get; } // x, y それぞれ1 ~ 9のどこにいるか
        public float YPosition { get; }

        public CharacterDefaultSetting(CharacterRoleType role, int index, string prefixId, Vector2Int position, float yPosition)
        {
            Id = $"{prefixId}_{role}_{index}";
            Role = role;
            Position = position;
            YPosition = yPosition;
        }
    }
    
    public sealed record CardData
    {
        public ulong Id { get; init; }
        public byte Cost { get; init; }
    }
}