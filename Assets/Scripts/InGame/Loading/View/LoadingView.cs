using R3;
using TacticsBoard.Common;
using UnityEngine;

namespace TacticsBoard.InGame.Loading
{
    public sealed class LoadingView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private SimpleAnimationTracker _simpleAnimationTracker;
        
        public Observable<Unit> OnAnimationCompleteAsObservable => _simpleAnimationTracker.OnAnimationCompleteAsObservable.AsUnitObservable();

        private void Awake()
        {
            _simpleAnimationTracker.OnAnimationCompleteAsObservable
                .Subscribe(_ => gameObject.SetActive(false))
                .AddTo(this);
        }
        
        public void StartFadeOutAnimation()
        {
            gameObject.SetActive(true);
            _canvasGroup.alpha = 1f;
            _simpleAnimationTracker.Play("Hide");
        }
    }
}