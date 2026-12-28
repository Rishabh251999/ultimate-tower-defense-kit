using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Rocket : MonoBehaviour, IProjectile, IPoolable
    {
        #region Constants/Readonly 

        private const float _arcHeight = 4f;
        private const float _turnSpeed = 900f;
        private const float _flightTime = 1f;
        private const float _hitDistance = 0.3f;
        private const float ParabolaPeakFactor = 4f;
        private const float _referenceDistance = 10f;

        #endregion

        #region Runtime State

        private float _scaledArcHeight;

        private Transform _target;

        private Vector3 _targetOffset;
        private Vector3 _start;

        private float _t;

        private Tween _tween;

        private WeaponPoolManager _weaponPoolManager;

        #endregion

        #region Unity Lifecycle

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            _target = target;
            _targetOffset = targetOffset;
            _start = transform.position;

            var end = target.position + targetOffset;
            var distance = Vector3.Distance(
                new Vector3(_start.x, 0f, _start.z),
                new Vector3(end.x, 0f, end.z));

            _scaledArcHeight = _arcHeight * (distance / _referenceDistance);

            _tween = DOTween.To(() => _t, x => _t = x, 1f, _flightTime).SetEase(Ease.Linear).
                OnUpdate(UpdatePosition).OnComplete(() =>
                {
                    // damage here
                    _weaponPoolManager.Release(gameObject);
                });
        }

        private void UpdatePosition()
        {
            if (_target is not { }) { _tween?.Kill(); Destroy(gameObject); return; }

            var end = _target.position + _targetOffset;
            var position = Vector3.Lerp(_start, end, _t);
            position.y += ParabolaPeakFactor * _scaledArcHeight * _t * (1f - _t);
            transform.position = position;

            var direction = (end - _start) + Vector3.up * (ParabolaPeakFactor * _scaledArcHeight * (1f - 2f * _t));

            if (direction.sqrMagnitude > 0.0001f)
            {
                var desiredRotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, _turnSpeed * Time.deltaTime);
            }

            var hit = (end - transform.position).sqrMagnitude <= _hitDistance * _hitDistance;
            if (hit)
            {
                _tween?.Kill();
                // damage here
                Destroy(gameObject);
            }
        }

        public void OnSpawn(WeaponPoolManager pool) => _weaponPoolManager = pool;

        public void OnDespawn() => _tween?.Kill();

        private void OnDestroy() => _tween?.Kill();

        #endregion
    }
}