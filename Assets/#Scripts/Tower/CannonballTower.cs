using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class CannonballTower : TowerBase
    {
        #region Constants/Readonly 

        private const float _weaponSpawnYOffset = 0.55f;

        private readonly string _enemyTag = "Enemy";

        private readonly Collider[] _targetBuffer = new Collider[20];

        #endregion

        #region Runtime References

        [Header("Runtime References")]
        [SerializeField] private Transform _muzzle;

        [Header("Recoil Settings")]
        [Space(2.5f)]
        [SerializeField] private float _recoilDistance = 0.2f;
        [SerializeField] private float _recoilDuration = 0.08f;
        [SerializeField] private float _returnDuration = 0.15f;

        #endregion

        #region Runtime State

        private Vector3 _initialPosition;

        private Transform _target;

        private Tween _recoilTween;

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

                if (distance < minRangeSqr)   // too close — skip
                    continue;

                if (distance >= closestDistance)
                    continue;

                closestDistance = distance;
                closestTarget = targetCollider.transform;
            }

            return closestTarget;
        }


        protected override void SpawnTower(TowerBuildState buildState)
        {
            base.SpawnTower(buildState);

            _muzzle = _spawnedPrefab.transform.GetChild(0);
            _initialPosition = _muzzle.localPosition;
        }

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var spawnPosition = _muzzle.position + new Vector3(0f, _weaponSpawnYOffset, 0f);

            var cannonball = Instantiate(_weaponPrefab, spawnPosition, Quaternion.identity, _muzzle.parent);
            cannonball.AddComponent<Cannonball>().Launch(_target);

            PlayRecoil();
        }

        private void PlayRecoil()
        {
            _recoilTween?.Kill();

            _muzzle.localPosition = _initialPosition;

            var recoilY = _initialPosition.y - _recoilDistance;

            _recoilTween = DOTween.Sequence().Append(_muzzle.DOLocalMoveY(recoilY, _recoilDuration).SetEase(Ease.InQuad))
                .Append(_muzzle.DOLocalMove(_initialPosition,_returnDuration).SetEase(Ease.OutCubic));
        }

        #endregion
    }
}