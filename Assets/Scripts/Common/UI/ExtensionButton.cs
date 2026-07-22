using R3;
using UnityEngine;
using UnityEngine.UI;

namespace Common
{
    public sealed class ExtensionButton : MonoBehaviour
    {
        [SerializeField] private Button _baseButton;
        
        public Observable<Unit> OnClickAsObservable() => _baseButton.OnClickAsObservable();
    }
}