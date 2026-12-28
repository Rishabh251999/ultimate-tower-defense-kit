using UnityEngine;

namespace UltimateTowerDefense
{
    public class ArcherTower : TowerBase
    {
        #region Runtime State

        private Transform[] _spawnPoints;

        #endregion

        #region Unity Lifecycle

        protected override void SpawnTower(TowerBuildState buildState)
        {
            base.SpawnTower(buildState);

            var root = _spawnedPrefab.transform;

            if (root.childCount > 0)
            {
                _spawnPoints = new Transform[root.childCount];
                for (var i = 0; i < root.childCount; i++)
                    _spawnPoints[i] = root.GetChild(i);
            }
            else
            {
                _spawnPoints = new[] { root };
            }
        }

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var parent = _spawnedPrefab.transform;
            var count = Mathf.Min(_projectileCount, _spawnPoints.Length);

            for (var i = 0; i < count; i++)
            {
                var point = _spawnPoints[i];
                var spawnPosition = point.position + new Vector3(0f, _weaponSpawnYOffset, 0f);

                var arrow = _weaponPoolManager.Spawn(_weaponPrefab, spawnPosition, Quaternion.identity, parent);

                if (arrow.TryGetComponent<Arrow>(out var arrowComponent))
                {
                    arrowComponent.Launch(_target);
                }
            }
        }

        #endregion
    }
}