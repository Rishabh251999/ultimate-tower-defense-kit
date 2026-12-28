using DG.Tweening;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class MageTower : TowerBase
    {
        #region Constants/Readonly

        private readonly Color _lowLevelColor = new(0.08f, 0.59f, 1f);   // Lvl1-3: Deep Blue
        private readonly Color _variantAColor = new(1f, 0.45f, 0f);       // Lvl4_A: Orange
        private readonly Color _variantBColor = new(1f, 0.15f, 0.75f);

        #endregion

        #region Runtime State

        private Transform _spawnPoint;

        #endregion

        #region Unity Lifecycle

        protected override void SpawnTower(TowerBuildState buildState)
        {
            base.SpawnTower(buildState);

            _spawnPoint = _spawnedPrefab.transform.GetChild(0);
        }

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var target = _target;
            var spawnPosition = _spawnPoint.position + new Vector3(0f, _weaponSpawnYOffset, 0f);
            var color = GetBoltColor();

            for (var i = 0; i < _projectileCount; i++)
            {
                var delay = i * _volleyDelay;
                DOVirtual.DelayedCall(delay, () => SpawnBolt(spawnPosition, color, target));
            }
        }

        private void SpawnBolt(Vector3 spawnPosition, Color color, Transform target)
        {
            var weapon = _weaponPoolManager.Spawn(_weaponPrefab, spawnPosition, 
                Quaternion.identity, _spawnPoint);

            if (weapon.TryGetComponent<MageBolt>(out var bolt))
            {
                bolt.SetColor(color);
                bolt.Launch(target);
            }
        }

        private Color GetBoltColor()
        {
            if (_towerLevel != TowerLevel.L4)
                return _lowLevelColor;

            return _towerVariant switch
            {
                TowerVariant.A => _variantAColor,
                TowerVariant.B => _variantBColor,
                _ => _lowLevelColor,
            };
        }

        #endregion
    }
}