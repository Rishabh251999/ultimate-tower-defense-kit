using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

namespace UltimateTowerDefense
{
    public class WeaponPoolManager : MonoBehaviour
    {
        #region Constants/Readonly 

        private const int _maxSize = 200;
        private const int _defaultCapacity = 20;

        #endregion

        #region Runtime State

        private readonly Dictionary<GameObject, GameObject> _instanceToPrefab = new();
        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _pools = new();

        #endregion

        #region Unity Lifecycle

        public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            var instance = GetOrCreatePool(prefab).Get();
            instance.transform.SetParent(parent, false);
            instance.transform.SetPositionAndRotation(position, rotation);
            return instance;
        }

        public void Release(GameObject instance)
        {
            if (!instance) return;
            if (_instanceToPrefab.TryGetValue(instance, out var prefab) && _pools.TryGetValue(prefab, out var pool))
                pool.Release(instance);
            else
                Destroy(instance);
        }

        private ObjectPool<GameObject> GetOrCreatePool(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool)) return pool;

            pool = new ObjectPool<GameObject>(
                createFunc: () => CreateInstance(prefab),
                actionOnGet: OnGet,
                actionOnRelease: OnRelease,
                actionOnDestroy: SafeDestroy,
                collectionCheck: false,
                defaultCapacity: _defaultCapacity,
                maxSize: _maxSize);

            _pools[prefab] = pool;
            return pool;
        }

        private GameObject CreateInstance(GameObject prefab)
        {
            var instance = Instantiate(prefab);
            _instanceToPrefab[instance] = prefab;
            return instance;
        }

        private void OnGet(GameObject instance)
        {
            instance.SetActive(true);
            foreach (var p in instance.GetComponents<IPoolable>()) p.OnSpawn(this);
        }

        private void OnRelease(GameObject instance)
        {
            foreach (var p in instance.GetComponents<IPoolable>()) p.OnDespawn();
            instance.transform.SetParent(transform, false);
            instance.SetActive(false);
        }

        private void SafeDestroy(GameObject instance)
        {
            if (Application.isPlaying)
                Destroy(instance);
            else
                DestroyImmediate(instance);
        }

        #endregion
    }
}