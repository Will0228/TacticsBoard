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

        public CharacterDefaultSetting(CharacterRoleType role, Vector2Int position, float yPosition)
        {
            Id = $"{role}_{position.x}_{position.y}";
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