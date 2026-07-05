using R3;
using UnityEngine;
using UnityEngine.UI;

namespace TacticsBoard.InGame.View
{
    public sealed class HUDView : MonoBehaviour
    {
        [SerializeField] private Button _displayHandButton;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => _displayHandButton.OnClickAsObservable();
    }
}