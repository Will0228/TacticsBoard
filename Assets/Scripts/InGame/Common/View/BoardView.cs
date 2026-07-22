using TacticsBoard.InGame.Character;
using UnityEngine;

namespace MyNamespace
{
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField]
        private Material _boardGridMaterial;

        // 9 * 9の盤面を意味している。この色が変わることでView上の盤面が移動可能かどうか判定できるように
        private Texture2D _gridTexture;
        private Color32[] _gridPixels;
        
        private static int IS_NORMAL_ACTION_ID = Shader.PropertyToID("_IsNormalAction");
        private static int MOVABLE_GRID_MAP_ID = Shader.PropertyToID("_MovableGridMap");

        private void Awake()
        {
            _gridTexture = new Texture2D(9, 9, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
            };
            _gridPixels = new Color32[9 * 9];
        }

        public void ChangeMaterialType(bool isNormal)
        {
            _boardGridMaterial.SetInteger(IS_NORMAL_ACTION_ID, isNormal ? 1 : 0);
        }
        
        public void SetMovableGrid(MapStatusType[,] movableStatusMaps)
        {
            for (int y = 1; y < movableStatusMaps.GetLength(1) - 1; y++) 
            {
                for (int x = 1; x < movableStatusMaps.GetLength(0) - 1; x++) 
                {
                    var rVal = (byte)((movableStatusMaps[y, x] & MapStatusType.Movable) != 0 ? 255 : 0);
                    var gVal = (byte)(
                        ((movableStatusMaps[y, x] & MapStatusType.Movable) != 0) &&
                        ((movableStatusMaps[y, x] & MapStatusType.ExistEnemy) != 0) ? 255 : 0);
                    _gridPixels[(y - 1) * 9 + (x - 1)] = new Color32(rVal, gVal, 0, 255);
                }
            }
            _gridTexture.SetPixels32(_gridPixels);
            _gridTexture.Apply();

            // マテリアルに渡す
            _boardGridMaterial.SetTexture(MOVABLE_GRID_MAP_ID, _gridTexture);
        }

        private void OnDestroy()
        {
            _gridTexture = null;
            _gridPixels = null;
        }
    }
}