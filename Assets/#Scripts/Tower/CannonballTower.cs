using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class CannonballTower : TowerBase
    {
        #region Constants/Readonly

        private const float _recoilDuration = 0.01f;
        private const float _recoilDistance = 1.8f;
        private const float _targetSpreadRadius = 0.3f;

        #endregion

        #region Runtime State

        private Transform _muzzle;

        private Transform[] _spawnPoints;

        private Vector3 _initialPosition;

        private Tween _recoilTween;

        #endregion

        #region Unity Lifecycle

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
            if (_towerLevel is TowerLevel.L1 or TowerLevel.L2)
            {
                PlayRecoil(() => FireProjectiles(_target));
            }

            else
            {
                FireProjectiles(_target);
            }
        }

        private void FireProjectiles(Transform target)
        {
            for (var i = 0; i < _spawnPoints.Length; i++)
            {
                var point = _spawnPoints[i];
                var spawnPosition = point.position + new Vector3(0f, _weaponSpawnYOffset, 0f);

                var weapon = _weaponPoolManager.Spawn(_weaponPrefab, spawnPosition,
                    Quaternion.identity, _muzzle.parent);

                if (weapon is { } w && w.TryGetComponent<IProjectile>(out var projectile))
                {
                    var angle = (360f / _spawnPoints.Length) * i;
                    var offset = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * _targetSpreadRadius;
                    projectile.Launch(target, offset);
                }
            }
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