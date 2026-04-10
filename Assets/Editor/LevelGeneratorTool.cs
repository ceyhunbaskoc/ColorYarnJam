using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class LevelGeneratorTool : EditorWindow
{
    private int levelCount = 500;
    private string savePath = "Assets/Resources/Levels";

    private enum Difficulty { Easy, Medium, Hard, SuperHard }

    private class DifficultyProfile
    {
        public int minYarns, maxYarns;
        public int minColumns, maxColumns;
        public int minX, maxX;
        public int minY, maxY;
        public int startingUnlockedSlots; 
        public int levelReward;

        public DifficultyProfile(int mnY, int mxY, int mnC, int mxC, int mnX, int mxX, int mnYGrid, int mxYGrid, int slots, int reward) // reward eklendi
        {
            minYarns = mnY; maxYarns = mxY;
            minColumns = mnC; maxColumns = mxC;
            minX = mnX; maxX = mxX;
            minY = mnYGrid; maxY = mxYGrid;
            startingUnlockedSlots = slots; 
            levelReward = reward;
        }
    }

    private DifficultyProfile easyProfile = new DifficultyProfile(5, 7, 2, 3, -2, 2, -1, 4, 2, 50);
    private DifficultyProfile mediumProfile = new DifficultyProfile(8, 10, 3, 4, -2, 2, -1, 4, 3, 100);
    private DifficultyProfile hardProfile = new DifficultyProfile(11, 13, 4, 5, -2, 2, -1, 4, 4, 150);
    private DifficultyProfile superHardProfile = new DifficultyProfile(14, 16, 5, 6, -2, 2, -1, 4, 5, 200);

    private Vector2 scrollPos;

    [MenuItem("KnitMatch Tools/Level Generator")]
    public static void ShowWindow()
    {
        GetWindow<LevelGeneratorTool>("Level Generator");
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        GUILayout.Label("KnitMatch - Ultimate Level Generator", EditorStyles.boldLabel);
        levelCount = EditorGUILayout.IntField("Total Levels:", levelCount);
        savePath = EditorGUILayout.TextField("Save Path:", savePath);

        EditorGUILayout.Space();

        DrawProfileGUI("EASY SETTINGS", easyProfile);
        DrawProfileGUI("MEDIUM SETTINGS", mediumProfile);
        DrawProfileGUI("HARD SETTINGS", hardProfile);
        DrawProfileGUI("SUPER HARD SETTINGS", superHardProfile);

        EditorGUILayout.Space();

        if (GUILayout.Button("Generate 500 Solvable Levels", GUILayout.Height(40)))
        {
            GenerateLevels();
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawProfileGUI(string title, DifficultyProfile profile)
    {
        GUILayout.BeginVertical("box");
        GUILayout.Label(title, EditorStyles.boldLabel);
        
        GUILayout.BeginHorizontal();
        profile.minYarns = EditorGUILayout.IntField("Min Yarns", profile.minYarns);
        profile.maxYarns = EditorGUILayout.IntField("Max Yarns", profile.maxYarns);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        profile.minColumns = EditorGUILayout.IntField("Min Columns", profile.minColumns);
        profile.maxColumns = EditorGUILayout.IntField("Max Columns", profile.maxColumns);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        profile.minX = EditorGUILayout.IntField("Min Grid X", profile.minX);
        profile.maxX = EditorGUILayout.IntField("Max Grid X", profile.maxX);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        profile.minY = EditorGUILayout.IntField("Min Grid Y", profile.minY);
        profile.maxY = EditorGUILayout.IntField("Max Grid Y", profile.maxY);
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        profile.startingUnlockedSlots = EditorGUILayout.IntField("Unlocked Slots", profile.startingUnlockedSlots);
        profile.levelReward = EditorGUILayout.IntField("Level Reward", profile.levelReward);
        GUILayout.EndHorizontal();

        GUILayout.EndVertical();
    }

    private void GenerateLevels()
    {
        if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

        int easyCount = 0, mediumCount = 0, hardCount = 0, superHardCount = 0;

        for (int i = 1; i <= levelCount; i++)
        {
            Difficulty diff = DetermineDifficulty(i);
            DifficultyProfile activeProfile = GetProfile(diff);

            GameLevelSO newLevel = CreateInstance<GameLevelSO>();
            newLevel.LevelIndex = i;
            
            newLevel.DifficultyName = diff == Difficulty.SuperHard ? "Super Hard" : diff.ToString();
            
            newLevel.StartingUnlockedSlots = activeProfile.startingUnlockedSlots;
            
            newLevel.levelReward = activeProfile.levelReward;

            GenerateTargetBoardByYarnCount(newLevel, activeProfile);

            GenerateSolvableMahjongLayout(newLevel, activeProfile);

            string assetPath = $"{savePath}/Level_{i:D3}.asset";
            AssetDatabase.CreateAsset(newLevel, assetPath);

            if (diff == Difficulty.Easy) easyCount++;
            else if (diff == Difficulty.Medium) mediumCount++;
            else if (diff == Difficulty.Hard) hardCount++;
            else superHardCount++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"<color=green>BAŞARILI!</color> {levelCount} Level Üretildi!\nEasy: {easyCount}, Medium: {mediumCount}, Hard: {hardCount}, SuperHard: {superHardCount}");
    }

    private Difficulty DetermineDifficulty(int levelIndex)
    {
        if (levelIndex <= 3) return Difficulty.Easy;
        if (levelIndex <= 10) return levelIndex % 2 == 0 ? Difficulty.Easy : Difficulty.Medium;
        if (levelIndex % 8 == 0) return Difficulty.SuperHard; 
        if (levelIndex % 4 == 0) return Difficulty.Hard;      
        return Difficulty.Medium; 
    }

    private DifficultyProfile GetProfile(Difficulty diff)
    {
        switch (diff)
        {
            case Difficulty.Easy: return easyProfile;
            case Difficulty.Medium: return mediumProfile;
            case Difficulty.Hard: return hardProfile;
            case Difficulty.SuperHard: return superHardProfile;
            default: return mediumProfile;
        }
    }

    private void GenerateTargetBoardByYarnCount(GameLevelSO level, DifficultyProfile profile)
    {
        level.Columns = new List<KnitColumnData>();
        System.Array colorsArray = System.Enum.GetValues(typeof(YarnColor));
        List<YarnColor> allColors = colorsArray.Cast<YarnColor>().ToList();

        bool forceMaxVariety = (profile == hardProfile || profile == superHardProfile);
        List<YarnColor> varietyPool = allColors.OrderBy(x => Random.value).ToList();

        int targetYarnCount = Random.Range(profile.minYarns, profile.maxYarns + 1);
        int colCount = Random.Range(profile.minColumns, profile.maxColumns + 1);

        for (int i = 0; i < colCount; i++)
        {
            level.Columns.Add(new KnitColumnData());
        }

        while (targetYarnCount > 0)
        {
            int randomCol = Random.Range(0, colCount);
            int blockHeight = Random.Range(1, 3);
            
            if (blockHeight > targetYarnCount) blockHeight = targetYarnCount;

            KnitBlockData block = new KnitBlockData();

            if (forceMaxVariety && varietyPool.Count > 0)
            {
                block.ColorType = varietyPool[0];
                varietyPool.RemoveAt(0);
            }
            else
            {
                block.ColorType = allColors[Random.Range(0, allColors.Count)];
            }

            block.Height = blockHeight;

            level.Columns[randomCol].Blocks.Add(block);
            targetYarnCount -= blockHeight;
        }

        level.Columns.RemoveAll(c => c.Blocks.Count == 0);

        var allBlocks = level.Columns.SelectMany(c => c.Blocks).ToList();
        if (allBlocks.Count > 0)
        {
            var uniqueColors = allBlocks.Select(b => b.ColorType).Distinct().ToList();
            if (uniqueColors.Count < 2)
            {
                YarnColor oldColor = allBlocks[0].ColorType;
                YarnColor newColor;
                do {
                    newColor = allColors[Random.Range(0, allColors.Count)];
                } while (newColor == oldColor);
                
                int randomIndex = Random.Range(0, allBlocks.Count);
                allBlocks[randomIndex].ColorType = newColor;
            }
        }
    }

    private struct YarnUnit
    {
        public YarnColor Color;
        public int DepthInColumn; 
    }

    private void GenerateSolvableMahjongLayout(GameLevelSO level, DifficultyProfile profile)
    {
        level.puzzleNodes = new List<YarnNodeData>();
        List<YarnUnit> allNeededYarns = new List<YarnUnit>();

        foreach (var col in level.Columns)
        {
            int currentDepth = 0;
            foreach (var block in col.Blocks)
            {
                int neededYarnAmount = Mathf.RoundToInt(block.Height);
                for (int y = 0; y < neededYarnAmount; y++)
                {
                    allNeededYarns.Add(new YarnUnit { Color = block.ColorType, DepthInColumn = currentDepth });
                    currentDepth++; 
                }
            }
        }

        allNeededYarns = allNeededYarns
            .OrderBy(y => y.DepthInColumn)
            .ThenBy(y => Random.value) 
            .ToList();

        int width = profile.maxX - profile.minX + 1; 
        int height = profile.maxY - profile.minY + 1;
        
        int requiredHeight = Mathf.CeilToInt(allNeededYarns.Count / (float)width);
        if (height < requiredHeight) height = requiredHeight;

        int offsetX = -profile.minX; 
        int offsetY = -profile.minY; 

        int[,] layerMap = new int[width, height];

        foreach (var yarnUnit in allNeededYarns)
        {
            Vector2Int arrayPos = GetBestPlacementPos(layerMap, width, height);
            
            int actualX = arrayPos.x - offsetX;
            int actualY = arrayPos.y - offsetY;

            YarnNodeData node = new YarnNodeData();
            node.colorType = yarnUnit.Color;
            node.gridPosition = new Vector2Int(actualX, actualY);
            
            level.puzzleNodes.Add(node);
            
            layerMap[arrayPos.x, arrayPos.y] = 1; 
        }

        CalculateStackLayers(level.puzzleNodes);
    }

    private Vector2Int GetBestPlacementPos(int[,] layerMap, int width, int height)
    {
        List<Vector2Int> candidates = new List<Vector2Int>();
        bool hasAnyPlaced = false;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (layerMap[x, y] >= 1)
                {
                    hasAnyPlaced = true;
                    break;
                }
            }
            if (hasAnyPlaced) break;
        }

        if (!hasAnyPlaced)
        {
            return new Vector2Int(width / 2, height / 2);
        }

        Vector2Int[] directions = new Vector2Int[] 
        { 
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right 
        };

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (layerMap[x, y] >= 1) continue;

                bool isAdjacentToFilled = false;

                foreach (var dir in directions)
                {
                    int nx = x + dir.x;
                    int ny = y + dir.y;

                    if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                    {
                        if (layerMap[nx, ny] >= 1)
                        {
                            isAdjacentToFilled = true;
                            break;
                        }
                    }
                }

                if (isAdjacentToFilled)
                {
                    candidates.Add(new Vector2Int(x, y));
                }
            }
        }

        if (candidates.Count == 0)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (layerMap[x, y] == 0) candidates.Add(new Vector2Int(x, y));
                }
            }
        }

        return candidates[Random.Range(0, candidates.Count)];
    }

    private void CalculateStackLayers(List<YarnNodeData> nodes)
    {
        var sortedNodes = nodes.OrderBy(n => n.gridPosition.y).ToList();

        foreach (var node in sortedNodes)
        {
            node.layer = 0; 
            var nodeBelow = sortedNodes.FirstOrDefault(n => 
                n.gridPosition.x == node.gridPosition.x && 
                n.gridPosition.y == node.gridPosition.y - 1);

            if (nodeBelow != null)
            {
                node.layer = nodeBelow.layer + 1;
            }
        }
    }
}