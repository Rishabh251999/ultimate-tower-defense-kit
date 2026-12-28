using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Cannonball : MonoBehaviour, IProjectile, IPoolable
    {
        #region Constants/Readonly 

        private const float _arcHeight = 4f;
        private const float _flightTime = 1f;
        private const float _spinSpeed = 720f;
        private const float ParabolaPeakFactor = 4f;
        private const float _referenceDistance = 10f;

        #endregion

        #region Runtime References

        [SerializeField] private ParticleSystem _smokeTrail;

        #endregion

        #region Runtime State

        private Vector3 _end;
        private Vector3 _start;
        private Vector3 _spinAxis;

        private float _t;

        private Tween _tween;

        private WeaponPoolManager _weaponPoolManager;

        #endregion

        #region Unity Lifecycle

        private void Update()
        {
            transform.Rotate(_spinAxis, _spinSpeed * Time.deltaTime, Space.World);
        }

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            _t = 0.0f;

            _start = transform.position;
            _end = target.position + targetOffset;

            var flatDir = new Vector3(_end.x - _start.x, 0f, _end.z - _start.z).normalized;
            _spinAxis = Vector3.Cross(Vector3.up, flatDir); // perpendicular to travel, horizontal axis

            var distance = Vector3.Distance(
                new Vector3(_start.x, 0f, _start.z),
                new Vector3(_end.x, 0f, _end.z));

            var scaledArcHeight = _arcHeight * (distance / _referenceDistance);

            _tween = DOTween.To(() => _t, x => _t = x, 1f, _flightTime).SetEase(Ease.Linear).
                OnUpdate(() => UpdatePosition(scaledArcHeight)).OnComplete(() =>
                {
                    _weaponPoolManager.Release(gameObject);
                });
        }

        private void UpdatePosition(float arcHeight)
        {
            var position = Vector3.Lerp(_start, _end, _t);
            position.y += ParabolaPeakFactor * arcHeight * _t * (1f - _t);
            transform.position = position;
        }

        public void OnSpawn(WeaponPoolManager pool)
        {
            _weaponPoolManager = pool;

            _smokeTrail.Clear();
            _smokeTrail.Play();
        }

        public void OnDespawn()
        {
            _tween?.Kill();

            _smokeTrail.Stop();
        }

        private void OnDestroy()
        {
            _tween?.Kill();

            _smokeTrail.Stop();
        }

        #endregion
    }
}