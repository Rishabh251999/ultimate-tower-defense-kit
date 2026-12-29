using System;
using UnityEngine;

namespace UltimateTowerDefense
{
    public class ArcherTower : TowerBase
    {
        #region Constants/Readonly

        private readonly Quaternion _arrowOffset = Quaternion.Euler(90f, 0f, 0f);

        #endregion

        #region Runtime State

        private ArcherSlot[] _archerSlots;

        private Transform _weaponParent;

        #endregion

        #region Unity Lifecycle

        protected override void Update()
        {
            base.Update();

            if (_target == null) return;

            foreach (var slot in _archerSlots)
            {
                var dir = slot.Archer.position - _target.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                    slot.Archer.rotation = Quaternion.LookRotation(dir);
            }
        }

        protected override void SpawnTower(TowerBuildState buildState)
        {
            base.SpawnTower(buildState);

            var root = _spawnedPrefab.transform;
            var count = root.childCount;

            _archerSlots = new ArcherSlot[count];

            for (var i = 0; i < count; i++)
            {
                var archer = root.GetChild(i);
                _archerSlots[i] = new ArcherSlot { Archer = archer, SpawnPoint = archer.GetChild(0) };
            }

            _weaponParent = root.GetChild(0);
        }

        protected override void Fire()
        {
            base.Fire();

            SpawnWeaponAndFire();
        }

        private void SpawnWeaponAndFire()
        {
            var count = Mathf.Min(_projectileCount, _archerSlots.Length);

            for (var i = 0; i < count; i++)
            {
                var slot = _archerSlots[i];

                var arrow = _weaponPoolManager.Spawn(_weaponPrefab, slot.SpawnPoint.position, 
                    slot.SpawnPoint.rotation * _arrowOffset, _weaponParent);

                if (arrow.TryGetComponent<Arrow>(out var arrowComponent))
                {
                    arrowComponent.Launch(_target);
                }
            }
        }

        #endregion

        [Serializable]
        private struct ArcherSlot
        {
            public Transform Archer;
            public Transform SpawnPoint;
        }
    }
}