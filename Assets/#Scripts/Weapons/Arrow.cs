using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class Arrow : MonoBehaviour, IPoolable
    {
        #region Constants/Readonly 

        private readonly float _speed = 30f;

        #endregion

        #region Runtime State

        private Tween _tween;

        private WeaponPoolManager _weaponPoolManager;

        #endregion

        public void Launch(Transform target)
        {
            var duration = Vector3.Distance(transform.position, target.position) / Mathf.Max(0.01f, _speed);

            _tween = transform.DOMove(target.position, duration).SetEase(Ease.Linear).OnComplete(() =>
            {
                _weaponPoolManager.Release(gameObject);
            });
        }

        public void OnSpawn(WeaponPoolManager pool) => _weaponPoolManager = pool;

        public void OnDespawn() => _tween?.Kill();

        private void OnDestroy() => _tween?.Kill();
    }
}