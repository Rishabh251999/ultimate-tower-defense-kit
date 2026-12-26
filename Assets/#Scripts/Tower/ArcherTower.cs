using UnityEngine;

namespace UltimateTowerDefense
{
    public class ArcherTower : TowerBase
    {
        #region Constants/Readonly

        private readonly string _enemyTag = "Enemy";

        private readonly Collider[] _targetBuffer = new Collider[20];

        #endregion

        #region Runtime State

        [SerializeField] private float _weaponSpawnYOffset = 1f;

        private Transform _target;

        private float _cooldownTimer;

        #endregion

        #region Unity Lifecycle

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

        private Transform FindTarget()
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

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var spawnPosition = transform.position + new Vector3(0f, _weaponSpawnYOffset, 0f);

            var arrow = Instantiate(_weaponPrefab, spawnPosition, 
                Quaternion.identity, transform.GetChild(0));
            if(arrow.TryGetComponent<IProjectile>(out var projectileComponent))
                projectileComponent.Launch(_target);
        }

        #endregion
    }
}