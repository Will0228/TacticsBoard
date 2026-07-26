using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using ZLinq;

namespace TacticsBoard.Common
{
    /// <summary>
    /// Addressableを用いてアセットをロードするクラス
    /// </summary>
    public sealed class AddressableAssetLoader : IAddressableAssetLoader
    {
        private readonly Dictionary<string, AsyncOperationHandle> _loadedAssetHandles = new();
        private readonly Dictionary<GameObject, AsyncOperationHandle> _loadedInstanceHandles = new();
        
        public async UniTask<T> LoadAssetAsync<T>(string key) where T : class
        {
            if (_loadedAssetHandles.TryGetValue(key, out var handle))
            {
                // 完了していればそのまま返す
                if (handle.IsDone)
                {
                    return handle.Result as T;
                }
                // ロード中なら完了を待つ
                await handle.ToUniTask();
                return handle.Result as T;
            }

            // 2. ロード開始（辞書登録のタイミングに注意）
            var newHandle = Addressables.LoadAssetAsync<T>(key);
            _loadedAssetHandles[key] = newHandle; // ロード開始時点で登録

            try
            {
                await newHandle.ToUniTask();

                if (newHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    return newHandle.Result as T;
                }
        
                throw new System.Exception($"Load failed: {newHandle.OperationException}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"アセットロード失敗: {key}. Error: {e.Message}");
                // 失敗したら即座に解放して辞書から削除
                Addressables.Release(newHandle);
                _loadedAssetHandles.Remove(key);
                return null;
            }
        }
        
        public async UniTask<T> LoadAssetAsync<T>(AssetReference assetReference, bool trackHandle = true)
            where T : class
        {
            var assetGUID = assetReference.AssetGUID;
            if (_loadedAssetHandles.TryGetValue(assetGUID, out var existingHandle))
            {
                if (existingHandle.IsValid() && existingHandle.IsDone)
                {
                    Debug.Log($"アセットはすでにロードされています : key = {assetGUID}. 既存のオブジェクトを渡します");
                    return existingHandle.Result as T;
                }
                else if (existingHandle.IsValid() && !existingHandle.IsDone)
                {
                    await existingHandle.ToUniTask();
                    return existingHandle.Result as T;
                }
            }
            
            Debug.Log($"アセットをインスタンス化します : {assetGUID}");
            var handle = assetReference.LoadAssetAsync<T>();
            await handle.ToUniTask();

            if (trackHandle)
            {
                _loadedAssetHandles[assetGUID] = handle;
            }

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                return handle.Result;
            }
            else
            {
                Debug.Log($"インスタンス化しようとしたアセット : {assetGUID}. エラー内容: {handle.OperationException}");
                Addressables.Release(handle);
                if (trackHandle)
                {
                    _loadedAssetHandles.Remove(assetGUID);
                }

                return null;
            }
        }

        public async UniTask<GameObject> InstantiateAssetAsync(string key, CancellationToken token, Transform parent = null, bool trackHandle = true)
        {
            if (_loadedAssetHandles.TryGetValue(key, out var existingHandle))
            {
                if (existingHandle.IsValid() && existingHandle.IsDone)
                {
                    Debug.Log($"アセットはすでにロードされています : key = {key}. 既存のオブジェクトを渡します");
                    return existingHandle.Result as GameObject;
                }
                else if (existingHandle.IsValid() && !existingHandle.IsDone)
                {
                    await existingHandle.ToUniTask(cancellationToken: token);
                    return existingHandle.Result as GameObject;
                }
            }
            
            Debug.Log($"アセットをインスタンス化します : {key}");
            var handle = Addressables.InstantiateAsync(key, parent);
            await handle.ToUniTask(cancellationToken: token);

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                var go = handle.Result;
                if (trackHandle)
                {
                    _loadedInstanceHandles[go] = handle;
                }
                
                return handle.Result;
            }
            else
            {
                Debug.Log($"インスタンス化しようとしたアセット : {key}. エラー内容: {handle.OperationException}");
                Addressables.Release(handle);
                if (trackHandle)
                {
                    _loadedAssetHandles.Remove(key);
                }

                return null;
            }
        }

        public UniTask<GameObject> InstantiateAssetAsync(AssetReferenceGameObject assetReferenceGameObject, Transform parent = null,
            bool trackHandle = true)
        {
            throw new System.NotImplementedException();
        }

        public async UniTask<GameObject> InstantiateAssetAsync(AssetReferenceGameObject assetReferenceGameObject, Transform parent = null, bool trackHandle = true, bool isPoolAvailable = true)
        {
            var assetGUID = assetReferenceGameObject.AssetGUID;
            if (!isPoolAvailable && _loadedAssetHandles.TryGetValue(assetGUID, out var existingHandle))
            {
                if (existingHandle.IsValid() && existingHandle.IsDone)
                {
                    Debug.Log($"アセットはすでにロードされています : key = {assetGUID}. 既存のオブジェクトを渡します");
                    return existingHandle.Result as GameObject;
                }
                else if (existingHandle.IsValid() && !existingHandle.IsDone)
                {
                    await existingHandle.ToUniTask();
                    return existingHandle.Result as GameObject;
                }
            }
            
            Debug.Log($"アセットをインスタンス化します : {assetGUID}");
            var handle = assetReferenceGameObject.InstantiateAsync(parent);
            await handle.ToUniTask();

            if (trackHandle)
            {
                _loadedAssetHandles[assetGUID] = handle;
            }

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                return handle.Result;
            }
            else
            {
                Debug.Log($"インスタンス化しようとしたアセット : {assetGUID}. エラー内容: {handle.OperationException}");
                Addressables.Release(handle);
                if (trackHandle)
                {
                    _loadedInstanceHandles.Remove(handle.Result);
                }

                return null;
            }
        }

        public void ReleaseAsset<T>(T asset)
        {
            var entry = _loadedAssetHandles
                .AsValueEnumerable()
                .FirstOrDefault(x => x.Value.Result?.Equals(asset) ?? false);

            if (entry.Value.IsValid())
            {
                Debug.Log($"リリースします : {entry.Key}");
                Addressables.Release(entry.Value);
                _loadedAssetHandles.Remove(entry.Key);
            }
            else
            { 
                Debug.LogError($"管理していないアセットをリリースしようとしています : {entry.Key}");
            }
        }

        public void ReleaseInstance(GameObject instance)
        {
            if (!instance)
            {
                return;
            }

            if (_loadedInstanceHandles.TryGetValue(instance, out AsyncOperationHandle handle))
            {
                if (handle.IsValid())
                {
                    Debug.Log($"リリースします : {instance.name}");
                    Addressables.ReleaseInstance(handle);
                    _loadedInstanceHandles.Remove(instance);
                }
            }
            else
            {
                Debug.Log($"管理していないインスタンスをリリースしようとしています : {instance.name}");
                GameObject.Destroy(instance);
            }
        }

        public void ReleaseAll()
        {
            Debug.Log("ReleaseAll");

            foreach (var pair in _loadedAssetHandles.ToList())
            {
                if (pair.Value.IsValid())
                {
                    Addressables.Release(pair.Value);
                }
            }
            _loadedAssetHandles.Clear();

            foreach (var pair in _loadedInstanceHandles.ToList())
            {
                if (pair.Value.IsValid())
                {
                    Addressables.ReleaseInstance(pair.Value);
                }
            }
            _loadedInstanceHandles.Clear();
        }
    }
}