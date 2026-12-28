using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class MageBolt : MonoBehaviour, IProjectile, IPoolable
    {
        #region Constants/Readonly

        private const float _speed = 10f;
        private const float _emissionIntensity = 2f;

        #endregion

        #region Runtime References

        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private TrailRenderer _trailRenderer;

        #endregion

        #region Runtime State

        private Tween _tween;
        private MaterialPropertyBlock _propBlock;

        private WeaponPoolManager _weaponPoolManager;

        #endregion

        #region Unity Lifecycle

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            if (!target) { _weaponPoolManager.Release(gameObject); return; }

            var end = target.position + targetOffset;
            var direction = end - transform.position;
            transform.rotation = Quaternion.LookRotation(direction);

            var distance = direction.magnitude;
            var duration = distance / Mathf.Max(0.01f, _speed);

            _tween = transform.DOMove(end, duration).SetEase(Ease.Linear).OnComplete(
                () => _weaponPoolManager.Release(gameObject));
        }

        public void SetColor(Color color)
        {
            _propBlock = new();
            _meshRenderer.GetPropertyBlock(_propBlock);
            _propBlock.SetColor("_BaseColor", color);
            _propBlock.SetColor("_EmissionColor", color * _emissionIntensity);
            _meshRenderer.SetPropertyBlock(_propBlock);

            if (_trailRenderer != null)
            {
                var grad = new Gradient();
                grad.SetKeys(
                    new[] { new(color, 0f), new GradientColorKey(color, 1f) },
                    new[] { new(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                _trailRenderer.colorGradient = grad;
            }
        }

        public void OnSpawn(WeaponPoolManager pool) => _weaponPoolManager = pool;

        public void OnDespawn() => _tween?.Kill();

        private void OnDestroy() => _tween?.Kill();

        #endregion
    }
}