using UnityEngine;

/// <summary>
/// Enum equivalents for all prefabs to be used in the pool
/// </summary>
public enum PoolObjectType
{
    None,
    Yarn,
    SolidTile,
    SolidSlot,
    ColumnContainer,
    SingleKnitBlock,
    YarnPopParticle,
    BlockBreakEffect,
    UIConfettiShowerEffect,
    UIFireworkParticle
    
    // An entry should be added here for each separate object.
}

/// <summary>
/// Matching prefabs with enums in Inspector
/// </summary>
[System.Serializable]
public class PoolMapping
{
    public PoolObjectType type;
    public GameObject prefab;
    
    [Tooltip("Pool'da başlangıçta kaç obje oluşturulacak")]
    public int initialSize = 10;
    
    [HideInInspector] public string containerName;
}