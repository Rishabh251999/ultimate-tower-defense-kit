using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class CannonballTower : TowerBase
    {
        #region Constants/Readonly 

        private readonly string _enemyTag = "Enemy";

        private readonly Collider[] _targetBuffer = new Collider[20];

        #endregion

        #region Runtime References

        [Header("Runtime References")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private Transform[] _spawnPoints;

        [Space(2.5f)]
        [SerializeField] private float _recoilDuration = 0.01f;
        [SerializeField] private float _recoilDistance = 1.8f;
        [SerializeField] private float _weaponSpawnYOffset = 1.0f;
        [SerializeField] private float _targetSpreadRadius = 0.3f;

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

                if (distance < minRangeSqr)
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

            if (_muzzle.childCount > 0)
            {
                _spawnPoints = new Transform[_muzzle.childCount];
                for (var i = 0; i < _muzzle.childCount; i++)
                    _spawnPoints[i] = _muzzle.GetChild(i);
            }
            else
            {
                _spawnPoints = new[] { _muzzle };
            }
        }

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var target = _target;

            PlayRecoil(() =>
            {
                for (var i = 0; i < _spawnPoints.Length; i++)
                {
                    var point = _spawnPoints[i];
                    var spawnPosition = point.position + new Vector3(0f, _weaponSpawnYOffset, 0f);

                    var weapon = Instantiate(_weaponPrefab, spawnPosition,
                        Quaternion.identity, _muzzle.parent);

                    if (weapon is { } w && w.TryGetComponent<IProjectile>(out var projectile))
                    {
                        var angle = (360f / _spawnPoints.Length) * i;
                        var offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * _targetSpreadRadius;
                        projectile.Launch(target, offset);
                    }
                }
            });
        }

        private void PlayRecoil(TweenCallback onDown)
        {
            _recoilTween?.Kill();

            _muzzle.localPosition = _initialPosition;

            var recoilY = _initialPosition.y - _recoilDistance;

            _recoilTween = DOTween.Sequence()
                .Append(_muzzle.DOLocalMoveY(recoilY, _recoilDuration).SetEase(Ease.InQuad))
                .AppendCallback(onDown)
                .Append(_muzzle.DOLocalMove(_initialPosition, _fireRate - 0.125f).SetEase(Ease.OutCubic));
        }

        #endregion
    }
}