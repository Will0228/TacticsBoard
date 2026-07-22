using UnityEngine;

namespace TacticsBoard.Common
{
    internal sealed class DontDestroyOnLoadObject : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(this);
        }
    }
}