using UnityEngine;

namespace UltimateTowerDefense
{
    public interface IProjectile
    {
        void Launch(Transform target, Vector3 targetOffset = default);
    }
}