using System;
using R3;
using UnityEngine;

namespace TacticsBoard.Common
{
    [RequireComponent(typeof(SimpleAnimation))]
    public sealed class SimpleAnimationTracker : MonoBehaviour
    {
        [SerializeField] private SimpleAnimation _simpleAnimation;
        
        private readonly Subject<string> _onAnimationCompleteSubject = new();
        public Observable<string> OnAnimationCompleteAsObservable => _onAnimationCompleteSubject;

        public void Play(string clipName)
        {
            _simpleAnimation.Play(clipName);
            StartCoroutine(WaitUntilFinished(clipName));
        }

        private System.Collections.IEnumerator WaitUntilFinished(string clipName)
        {
            var state = _simpleAnimation.GetState(clipName);
            while (state.normalizedTime < 1.0f)
            {
                yield return null;
            }

            _onAnimationCompleteSubject.OnNext(clipName);
        }

        private void OnDestroy()
        {
            _onAnimationCompleteSubject?.Dispose();
        }
    }
}
