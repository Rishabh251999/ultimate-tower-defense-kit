using System;
using UnityEngine;

namespace UltimateTowerDefense
{
    public abstract class TowerBase : MonoBehaviour
    {
        #region Constants/Readonly

        protected const string _enemyTag = "Enemy";

        protected readonly Collider[] _targetBuffer = new Collider[20];

        #endregion

        #region Scripts References

        [Header("Scripts")]
        [SerializeField] protected TowerDataSO _towerData;

        #endregion

        #region Runtime References

        [Header("Runtime References")]
        [Space(5f)]
        [SerializeField] protected TowerLevel _towerLevel;
        [SerializeField] protected TowerVariant _towerVariant;

        protected TowerBuildState _currentBuildState;

        protected GameObject _weaponPrefab;
        protected GameObject _spawnedPrefab;

        protected Transform _target;

        protected float _minRange;
        protected float _maxRange;
        protected float _fireRate;
        protected float _volleyDelay;   
        protected float _cooldownTimer;
        protected float _weaponSpawnYOffset;

        protected int _projectileCount;

        protected bool IsOperational => _currentBuildState == TowerBuildState.Finished;

        #endregion

        #region Unity Lifecycle

        protected virtual void Start()
        {
            SetBuildState(TowerBuildState.Finished);
        }

        private void Update()
        {
            if (!IsOperational) return;

            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer > 0f) return;

            _target = FindTarget();
            if (_target is not { }) return;

            Fire();
            _cooldownTimer = _fireRate;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, _minRange);

            Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, _maxRange);
        }

        protected Transform FindTarget()
        {
            var hitCount = Physics.OverlapSphereNonAlloc(transform.position, _maxRange, _targetBuffer);

            Transform closestTarget = null;
            var closestDistance = float.MaxValue;

            var minRangeSqr = _minRange * _minRange;

            for (var i = 0; i < hitCount; i++)
            {
                var targetCollider = _targetBuffer[i];

                if (!targetCollider.CompareTag(_enemyTag))
                    continue;

                var distance = (targetCollider.transform.position - transform.position).sqrMagnitude;

                if (distance < minRangeSqr)
                    continue;

                if (distance >= closestDistance)
                    continue;

                closestDistance = distance;
                closestTarget = targetCollider.transform;
            }

            return closestTarget;
        }

        protected virtual void SetBuildState(TowerBuildState buildState)
        {
            switch (buildState)
            {
                case TowerBuildState.Finished:
                    _currentBuildState = TowerBuildState.Finished;
                    SpawnTower(_currentBuildState);
                    break;

                case TowerBuildState.Destroyed:
                    _currentBuildState = TowerBuildState.Destroyed;
                    SpawnTower(_currentBuildState);
                    break;
            }
        }

        protected virtual void SpawnTower(TowerBuildState buildState)
        {
            var levelData = Array.Find(_towerData.levels, x => x.level == _towerLevel);

            var prefabState = Array.Find(levelData.prefabs, x => x.variant == _towerVariant && x.state == buildState);
            
            var weaponData = Array.Find(levelData.weapons, x => x.variant == _towerVariant);

            _minRange = levelData.minRange;
            _maxRange = levelData.maxRange;
            _fireRate = levelData.fireRate;

            _volleyDelay = weaponData.volleyDelay;
            _projectileCount = weaponData.projectileCount;
            _weaponSpawnYOffset = weaponData.WeaponSpawnYOffset;

            _weaponPrefab = weaponData.weaponPrefab;

            if (_spawnedPrefab is { })
                Destroy(_spawnedPrefab);

            _spawnedPrefab = Instantiate(prefabState.prefab, transform);
            _spawnedPrefab.transform.localScale = new(0.25f, 0.25f, 0.25f);
        }

        protected virtual void Fire()
        {

        }

        #endregion
    }
}