using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace TacticsBoard
{
    public enum DialogType
    {
        None,
        UsedCardDialog
    }
    
    [Serializable]
    public sealed class DialogTypeToAddress
    {
        public DialogType DialogType;
        public string AddressableKey;
    }
    
    [CreateAssetMenu]
    public sealed class DialogRegistry : ScriptableObject
    {
        [SerializeField] private List<DialogTypeToAddress> _dialogList;

        private Dictionary<DialogType, string> _cache;
        public IReadOnlyDictionary<DialogType, string> GetCache()
        {
            if (_cache == null)
            {
                _cache = new Dictionary<DialogType, string>();
                foreach (var item in _dialogList)
                {
                    _cache.Add(item.DialogType, item.AddressableKey);
                }
            }
            
            return _cache;
        }
    }
}