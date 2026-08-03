using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace TacticsBoard.InGame.Common
{
    public sealed class StartPlayerTurnDirectionView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TextMeshProUGUI _text;
        
        public async UniTask FireActionAsync(string text)
        {
            _text.text = text;

            await UniTask.WaitForSeconds(1);
            while (_canvasGroup.alpha > 0)
            {
                _canvasGroup.alpha -= 0.01f;
                await UniTask.WaitForEndOfFrame();
            }
        }
        
        public void ManualDestroy() => Destroy(gameObject);
    }
}