using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Arrow : MonoBehaviour, IProjectile
    {
        [SerializeField] private float _speed = 1f;

        private Tween _tween;

        public void Launch(Transform target, Vector3 targetOffset = default)
        {
            var end = target.position + targetOffset;
            var direction = end - transform.position;

            transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(-90f, 0f, 0f);

            var distance = direction.magnitude;
            var duration = distance / Mathf.Max(0.01f, _speed);

            _tween = transform.DOMove(end, duration)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    // damage here
                    Destroy(gameObject);
                });
        }

        private void OnDestroy() => _tween?.Kill();
    }
}