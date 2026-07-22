using R3;
using UnityEngine;
using UnityEngine.UI;

namespace TacticsBoard.InGame.Common
{
    public sealed class HUDView : MonoBehaviour
    {
        [SerializeField] private Button _displayHandButton;
        [SerializeField] private Button _displayOpponentUsedCardButton;
        
        public Observable<Unit> OnDisplayHandButtonClickedAsObservable => _displayHandButton.OnClickAsObservable();
        public Observable<Unit> OnDisplayOpponentUsedCardClickedAsObservable => _displayOpponentUsedCardButton.OnClickAsObservable();
    }
}