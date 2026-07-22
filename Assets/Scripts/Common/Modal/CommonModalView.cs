using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TacticsBoard.Common
{
    public sealed class CommonModalView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private Button _closeButton;
        
        public Observable<Unit> OnClickCloseButtonAsObservable => _closeButton.OnClickAsObservable();

        private void Awake()
        {
            if (_title == null)
            {
                _title.gameObject.SetActive(false);
            }

            if (_closeButton == null)
            {
                _closeButton.gameObject.SetActive(false);
            }
        }
    }
}