using R3;
using UnityEngine;

namespace TacticsBoard.InGame.Common
{
    public sealed class BoardTapHandler : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _boardLayerMask;

        private const int GRID_COUNT = 9;

        private readonly Subject<Vector2Int> _onGridTappedSubject = new();
        public Observable<Vector2Int> OnGridTappedAsObservable() => _onGridTappedSubject;

        public void ManualUpdate(float deltaTime)
        {
            if (Input.GetMouseButton(0))
            {
                ProcessTap();
            }
        }
        
        private void ProcessTap()
        {
            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            
            if (Physics.Raycast(ray, out RaycastHit hit, 100, _boardLayerMask))
            {
                var uv = hit.textureCoord;
                var x = Mathf.FloorToInt(uv.x * GRID_COUNT);
                var y = Mathf.FloorToInt(uv.y * GRID_COUNT);

                // 取得しているx, yは0 ~ 8 なので実際の盤面の-4 ~ 4に調整する
                var tappedPosition = new Vector2Int(x - 4, y - 4);
                _onGridTappedSubject.OnNext(tappedPosition);
            }
        }

        private void OnDestroy()
        {
            _onGridTappedSubject.Dispose();
        }
    }
}