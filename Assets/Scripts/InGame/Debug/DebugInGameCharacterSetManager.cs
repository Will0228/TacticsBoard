#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace TacticsBoard.InGameDebug
{
    public sealed class DebugInGameCharacterSetManager : MonoBehaviour
    {
        [SerializeField] private GameObject _prefabToSpawn;
        [SerializeField] private Vector3 _setPosition;
        [SerializeField] private Vector3 _setRotation;
        [SerializeField] private Vector3 _setScale = new Vector3(0.5f, 0.5f, 0.5f);
        
        private GameObject _spawnedInstance;
        
        public GameObject PrefabToSpawn => _prefabToSpawn;
        public Vector3 SetPosition => _setPosition;
        public Vector3 SetRotation => _setRotation;
        public Vector3 SetScale => _setScale;

        public void SetSpawnedInstance(GameObject spawnedInstance) => _spawnedInstance = spawnedInstance;

        private void Awake()
        {
#if UNITY_EDITOR
            Destroy(_spawnedInstance);
            Destroy(gameObject);
#endif
        }
    }
    
    [CustomEditor(typeof(DebugInGameCharacterSetManager))]
    public sealed class DebugInGameCharacterSetManagerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            if (GUILayout.Button("Spawn Character"))
            {
                var manager = (DebugInGameCharacterSetManager)target;
                Spawn(manager);
            }
        }

        private void Spawn(DebugInGameCharacterSetManager manager)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(manager.PrefabToSpawn);
            instance.transform.position = manager.SetPosition;
            instance.transform.rotation = Quaternion.Euler(manager.SetRotation);
            instance.transform.localScale = manager.SetScale;
            manager.SetSpawnedInstance(instance);
            
            Undo.RegisterCreatedObjectUndo(instance, "Spawn Character");
            Selection.activeGameObject = instance;
        }
    }
}

#endif