using UnityEngine;

namespace UltimateTowerDefense
{
    public class Cannonball : MonoBehaviour
    {
        #region Runtime State

        [SerializeField] private float _flightTime = 1f;
        [SerializeField] private float _arcHeight = 4f;

        private Vector3 _start;
        private Vector3 _end;

        private float _elapsed;


        #endregion

        #region Unity Lifecycle

        private void Update()
        {
            _elapsed += Time.deltaTime;
            var t = Mathf.Clamp01(_elapsed / _flightTime);

            var position = Vector3.Lerp(_start, _end, t);
            position.y += 4f * _arcHeight * t * (1f - t);
            transform.position = position;

            if (t < 1f) return;

            // damage here
            Destroy(gameObject);
        }

        internal void Launch(Transform target)
        {
            _start = transform.position;
            _end = target.position;
        }

        #endregion
    }
}