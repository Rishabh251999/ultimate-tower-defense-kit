using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Cannonball : MonoBehaviour, IProjectile
    {
        [SerializeField] private float _flightTime = 1f;
        [SerializeField] private float _arcHeight = 4f;
        [SerializeField] private float _referenceDistance = 10f;

        private Vector3 _start;
        private Vector3 _end;
        private float _t;
        private Tween _tween;

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            _start = transform.position;
            _end = target.position + targetOffset;

            var distance = Vector3.Distance(
                new Vector3(_start.x, 0f, _start.z),
                new Vector3(_end.x, 0f, _end.z));

            var scaledArcHeight = _arcHeight * (distance / _referenceDistance);

            _tween = DOTween.To(() => _t, x => _t = x, 1f, _flightTime)
                .SetEase(Ease.Linear)
                .OnUpdate(() => UpdatePosition(scaledArcHeight))
                .OnComplete(() =>
                {
                    // damage here
                    Destroy(gameObject);
                });
        }

        private void UpdatePosition(float arcHeight)
        {
            var position = Vector3.Lerp(_start, _end, _t);
            position.y += 4f * arcHeight * _t * (1f - _t);
            transform.position = position;
        }

        private void OnDestroy() => _tween?.Kill();
    }
}