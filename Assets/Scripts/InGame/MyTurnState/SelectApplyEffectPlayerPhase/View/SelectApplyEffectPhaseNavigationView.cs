using Common;
using R3;
using UnityEngine;

namespace TacticsBoard.InGame.MyTurn
{
    public sealed class SelectApplyEffectPhaseNavigationView : MonoBehaviour
    {
        [SerializeField] private ExtensionButton _backButton;
        [SerializeField] private ExtensionButton _changeTargetLeftButton;
        [SerializeField] private ExtensionButton _changeTargetRightButton;
        
        public Observable<Unit> OnClickBackButtonAsObservable() => _backButton.OnClickAsObservable();
        public Observable<int> OnClickChangeTargetLeftButtonAsObservable() => _changeTargetLeftButton.OnClickAsObservable().Select(_ => -1);
        public Observable<int> OnClickChangeTargetRightButtonAsObservable() => _changeTargetRightButton.OnClickAsObservable().Select(_ => 1);
        
        public void SetActive(bool isActive) => gameObject.SetActive(isActive);
    }
}