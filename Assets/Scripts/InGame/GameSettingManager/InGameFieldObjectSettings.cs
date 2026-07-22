using UnityEngine;

namespace TacticsBoard.InGame.GameSettingManager
{
    /// <summary>
    /// インゲームのオブジェクト参照をInGameManagerに渡すだけ。それ以上の用途で使用しない
    /// </summary>
    public sealed class InGameFieldObjectSettings : MonoBehaviour
    {
        [SerializeField] private Transform _myTeamRoot;
        [SerializeField] private Transform _opponentTeamRoot;
        
        public Transform MyTeamRoot => _myTeamRoot;
        public Transform OpponentTeamRoot => _opponentTeamRoot;
    }
}