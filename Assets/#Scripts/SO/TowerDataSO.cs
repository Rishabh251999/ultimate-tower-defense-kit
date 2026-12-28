using System;
using UnityEngine;

namespace UltimateTowerDefense
{
    #region Enums

    public enum WeaponType
    {
        Arrow,
        Rocket,
        MageBolt,
        Cannonball,
    }

    public enum TowerType
    {
        Mage,
        Archer,
        Cannonball,
    }

    public enum TowerLevel
    {
        L1,
        L2,
        L3,
        L4
    }

    public enum TowerVariant
    {
        Default,
        A,
        B
    }

    public enum TowerBuildState
    {
        Finished,
        Destroyed
    }

    #endregion

    #region Structs

    [Serializable]
    public struct TowerPrefabState
    {
        public TowerVariant variant;

        public TowerBuildState state;

        public GameObject prefab;
    }

    [Serializable]
    public struct TowerWeaponData
    {
        public float volleyDelay;
        public float WeaponSpawnYOffset;

        public int projectileCount;

        public TowerVariant variant;

        public WeaponType weaponType;

        public GameObject weaponPrefab;
    }

    #endregion

    #region Classes

    [Serializable]
    public sealed class TowerLevelData
    {
        public TowerLevel level;

        public float damage;
        public float minRange;
        public float maxRange;
        public float fireRate;

        public TowerWeaponData[] weapons;

        public TowerPrefabState[] prefabs;
    }

    [CreateAssetMenu(fileName = "NewTowerData", menuName = "Tower Defense/Tower Data")]
    public sealed class TowerDataSO : ScriptableObject
    {
        public TowerType towerType;
        public TowerLevelData[] levels = new TowerLevelData[4];
    }

    #endregion
}