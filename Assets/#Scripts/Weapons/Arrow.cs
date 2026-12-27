using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Arrow : MonoBehaviour
    {
        #region Constants/Readonly 

        private readonly float _speed = 20f;

        #endregion

        #region Runtime State

        private Tween _tween;

        #endregion

        public void Launch(Transform target)
        {
            var end = target.position;
            var direction = end - transform.position;

            transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(-90f, 0f, 0f);

            var distance = direction.magnitude;
            var duration = distance / Mathf.Max(0.01f, _speed);

            _tween = transform.DOMove(end, duration).SetEase(Ease.Linear).OnComplete(() =>
                {
                    Destroy(gameObject);
                });
        }

        private void OnDestroy() => _tween?.Kill();
    }
}