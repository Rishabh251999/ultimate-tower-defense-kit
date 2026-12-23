using System;
using UnityEngine;

#region Enums

public enum WeaponType
{
    Arrow,
    Cannonball,
}

public enum TowerType
{
    Archer,
    Cannon,
    Mage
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
    UnderConstruction,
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