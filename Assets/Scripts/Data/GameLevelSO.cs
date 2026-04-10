using System;
using System.Collections.Generic;
using UnityEngine;

// --- ÖRÜLECEK TAHTA (BOARD) VERİLERİ ---
[Serializable]
public class KnitBlockData
{
    public YarnColor ColorType;
    public float Height = 1f; 
}

[Serializable]
public class KnitColumnData
{
    public List<KnitBlockData> Blocks = new List<KnitBlockData>();
}

[Serializable]
public class YarnNodeData
{
    public Vector2Int gridPosition;
    public int layer;
    public YarnColor colorType;
}

[CreateAssetMenu(fileName = "Level_001", menuName = "Knit Game/New Combined Level", order = 1)]
public class GameLevelSO : ScriptableObject
{
    [Header("Level Settings")]
    public int LevelIndex;
    
    [Header("Knitting Target Board")]
    public List<KnitColumnData> Columns = new List<KnitColumnData>();

    [Header("Mahjong Yarn Layout")]
    public List<YarnNodeData> puzzleNodes = new List<YarnNodeData>();
    
    public int StartingUnlockedSlots = 3;
    public int levelReward;
    public string DifficultyName;
}