using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Rocket : MonoBehaviour, IProjectile, IPoolable
    {
        #region Constants/Readonly 

        private const float _speed = 12f;
        private const float _turnSpeed = 720f;
        private const float _hitDistance = 0.3f;
        private const float _maxLifetime = 5f;
        private const float _launchHeight = 2.5f;
        private const float _launchDuration = 0.35f;

        #endregion

        #region Runtime State

        private WeaponPoolManager _weaponPoolManager;

        private Transform _target;

        private Vector3 _targetOffset;
        private Vector3 _lastKnownPosition;

        private Quaternion _aimRotation;

        private bool _isReturningToPool;
        private bool _isAscending;

        private Tween _lifetimeTween;

        #endregion

        #region Unity Lifecycle

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            if (target == null)
            {
                ReturnToPool();
                return;
            }

            _target = target;
            _targetOffset = targetOffset;
            _lastKnownPosition = target.position + targetOffset;
            _aimRotation = transform.rotation;
            _isReturningToPool = false;
            _isAscending = true;

            var climbTarget = transform.position + Vector3.up * _launchHeight;

            _lifetimeTween = DOTween.Sequence().Append(transform.DOMove(climbTarget, _launchDuration).SetEase(Ease.OutQuad))
                .AppendCallback(() => _isAscending = false).AppendInterval(_maxLifetime).AppendCallback(() =>
                {
                    // missed / target gone too long, self-destruct
                    ReturnToPool();
                });
        }

        private void Update()
        {
            if (_isReturningToPool || _isAscending) return;

            UpdatePosition();
        }

        private void UpdatePosition()
        {
            // keep homing on last known point if target is destroyed mid-flight
            if (_target is { })
                _lastKnownPosition = _target.position + _targetOffset;

            var toTarget = _lastKnownPosition - transform.position;

            if (toTarget.sqrMagnitude > 0.0001f)
            {
                var desiredRotation = Quaternion.LookRotation(toTarget) * Quaternion.Euler(90f, 0f, 0f);
                _aimRotation = Quaternion.RotateTowards(_aimRotation, desiredRotation, _turnSpeed * Time.deltaTime);
                transform.rotation = _aimRotation;
            }

            var forward = _aimRotation * Vector3.up;
            transform.position += forward * (_speed * Time.deltaTime);

            if (toTarget.sqrMagnitude <= _hitDistance * _hitDistance)
            {
                OnImpact();
            }
        }

        private void OnImpact()
        {
            if (_isReturningToPool) return;

            // damage here
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (_isReturningToPool) return;

            _isReturningToPool = true;

            _lifetimeTween?.Kill();
            _lifetimeTween = null;

            _weaponPoolManager.Release(gameObject);
        }

        public void OnSpawn(WeaponPoolManager pool)
        {
            _weaponPoolManager = pool;
            _isReturningToPool = false;
        }

        public void OnDespawn()
        {
            _lifetimeTween?.Kill();
            _lifetimeTween = null;

            _target = null;
            _targetOffset = Vector3.zero;
        }

        private void OnDestroy() => _lifetimeTween?.Kill();

        #endregion
    }
}