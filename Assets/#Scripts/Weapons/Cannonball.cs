using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Cannonball : MonoBehaviour, IProjectile, IPoolable
    {
        #region Constants/Readonly
        private const float _arcHeight = 4f;
        private const float _minMortarHeight = 8f; // Guarantees a vertical shot even at point-blank range
        private const float _maxMortarHeight = 14f; // Peak height for far targets
        private const float _flightTime = 1.35f; // Slightly longer hang-time for vertical feel
        private const float _spinSpeed = 720f;
        private const float ParabolaPeakFactor = 4f;
        private const float _referenceDistance = 10f;

        #endregion

        #region Runtime State

        private WeaponPoolManager _weaponPoolManager;

        private Vector3 _end;
        private Vector3 _start;
        private Vector3 _spinAxis;

        private float _t;

        private bool _isReturningToPool;

        private Tween _tween;

        #endregion

        #region Unity Lifecycle

        private void Update()
        {
            if (_isReturningToPool) return;

            transform.Rotate(_spinAxis, _spinSpeed * Time.deltaTime, Space.World);
        }

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            if (target == null)
            {
                ReturnToPool();
                return;
            }

            _isReturningToPool = false;

            _t = 0.0f;

            _start = transform.position;
            _end = target.position + targetOffset;

            var flatDir = new Vector3(_end.x - _start.x, 0f, _end.z - _start.z).normalized;
            _spinAxis = flatDir != Vector3.zero ? Vector3.Cross(Vector3.up, flatDir) : Vector3.right;

            var distance = Vector3.Distance(new(_start.x, 0f, _start.z), new(_end.x, 0f, _end.z));

            // Clamp height so close targets still get a high vertical lob
            var scaledArcHeight = Mathf.Clamp(_arcHeight * (distance / _referenceDistance), _minMortarHeight, _maxMortarHeight);

            _tween = DOTween.To(() => _t, x => _t = x, 1f, _flightTime).SetEase(Ease.Linear)
                .OnUpdate(() => UpdatePosition(scaledArcHeight)).OnComplete(() =>
                {
                    // TODO: Trigger AoE splash damage / explosion VFX here before releasing
                    ReturnToPool();
                });
        }

        private void UpdatePosition(float arcHeight)
        {
            // EaseInQuad on horizontal travel makes the shell shoot straighter up at the start and drop steeper at the end
            float horizontalT = _t * _t;
            var position = Vector3.Lerp(_start, _end, horizontalT);

            // Asymmetric parabola: rises fast, hangs near peak, drops vertically
            float verticalCurve = ParabolaPeakFactor * arcHeight * _t * (1f - _t);
            position.y += verticalCurve;

            transform.position = position;
        }

        private void ReturnToPool()
        {
            if (_isReturningToPool) return;

            _isReturningToPool = true;

            _tween?.Kill();
            _tween = null;

            _weaponPoolManager.Release(gameObject);
        }

        public void OnSpawn(WeaponPoolManager pool)
        {
            _weaponPoolManager = pool;
            _isReturningToPool = false;
            _t = 0f;
            _spinAxis = Vector3.zero;
        }

        public void OnDespawn()
        {
            _isReturningToPool = true;

            _tween?.Kill();
            _tween = null;

            _spinAxis = Vector3.zero;
        }

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        #endregion
    }
}