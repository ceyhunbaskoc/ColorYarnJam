using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class MahjongBoardManager : MonoBehaviour
{
    [Header("Level Data")]
    public GameLevelSO currentLevel;

    [Header("Progression")]
    public int currentLevelIndex = 1;

    [Header("Dependencies")]
    public BoardGenerator boardGenerator;
    public GameManager gameManager;

    [Header("Grid Settings")]
    public float cellSize = 1.2f;    
    public float layerHeight = 0.6f; 

    [Header("Background Board Settings")]
    public int gridStartX = -4;
    public int gridStartY = -5;
    public int gridWidth = 9;
    public int gridHeight = 10;

    private List<YarnObject> _activeYarns = new List<YarnObject>();
    
    public event Action<int> OnLevelIndexChanged;
    public event Action OnLevelLoaded;

    private void Start()
    {
        currentLevelIndex = PlayerPrefs.GetInt("currentLevelIndex", currentLevelIndex);
        OnLevelIndexChanged?.Invoke(currentLevelIndex);
        gameManager.OnNextLevel += LoadNextLevel;
        gameManager.OnGameStarted += ReloadCurrentLevel; 
        gameManager.OnRestartGame += ReloadCurrentLevel;
        gameManager.OnLevelCompleted += IncreaseLevelIndex;
    }

    private void OnDestroy()
    {
        gameManager.OnNextLevel -= LoadNextLevel;
        gameManager.OnGameStarted -= ReloadCurrentLevel;
        gameManager.OnRestartGame -= ReloadCurrentLevel;
        gameManager.OnLevelCompleted -= IncreaseLevelIndex;
    }

    private void ReloadCurrentLevel()
    {
        LoadLevel(currentLevelIndex);
    }
    public void LoadLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;

        string levelPath = $"Levels/Level_{currentLevelIndex:D3}"; 
        GameLevelSO loadedLevel = Resources.Load<GameLevelSO>(levelPath);

        if (loadedLevel != null)
        {
            currentLevel = loadedLevel;
            
            BuildMahjongBoard();
            
            if (boardGenerator != null)
            {
                boardGenerator.currentLevel = currentLevel;
                boardGenerator.BuildBoard();
            }
            
            OnLevelLoaded?.Invoke(); 
        }
        else
        {
            currentLevelIndex = 1;
            LoadLevel(currentLevelIndex);
        }
    }
    public void LoadNextLevel()
    {
        OnLevelIndexChanged?.Invoke(currentLevelIndex);
        PlayerPrefs.SetInt("currentLevelIndex", currentLevelIndex);
        LoadLevel(currentLevelIndex);
    }

    public void BuildMahjongBoard()
    {
        DOTween.KillAll();
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            PooledObjectManager.Instance.ReturnToPool(transform.GetChild(i).gameObject);
        }
        _activeYarns.Clear();

        if (currentLevel == null) return;

        HashSet<Vector2Int> holePositions = new HashSet<Vector2Int>();
        
        foreach (var node in currentLevel.puzzleNodes)
        {
            holePositions.Add(node.gridPosition);
        }

        for (int x = gridStartX; x < gridStartX + gridWidth; x++)
        {
            for (int y = gridStartY; y < gridStartY + gridHeight; y++)
            {
                Vector2Int currentPos = new Vector2Int(x, y);

                if (!holePositions.Contains(currentPos))
                {
                    Vector3 localTilePos = new Vector3(x * cellSize, y * cellSize, 1f);
                    Vector3 worldTilePos = transform.TransformPoint(localTilePos);
                    GameObject tile = PooledObjectManager.Instance.Spawn(PoolObjectType.SolidTile, worldTilePos, transform.rotation, transform);
                }
                else
                {
                    Vector3 localSlotPos = new Vector3(x * cellSize, y * cellSize, 1f);
                    Vector3 worldSlotPos = transform.TransformPoint(localSlotPos);
                    GameObject slot = PooledObjectManager.Instance.Spawn(PoolObjectType.SolidSlot, worldSlotPos, transform.rotation, transform);
                }
            }
        }

        foreach (var node in currentLevel.puzzleNodes)
        {
            Vector3 localSpawnPos = new Vector3(
                node.gridPosition.x * cellSize, 
                node.gridPosition.y * cellSize, 
                0.75f); 

            Vector3 worldSpawnPos = transform.TransformPoint(localSpawnPos);

            GameObject yarnObj = PooledObjectManager.Instance.Spawn(PoolObjectType.Yarn, worldSpawnPos, transform.rotation, transform);
            YarnObject yarn = yarnObj.GetComponent<YarnObject>();
        
            yarn.SetColor(node.colorType);
            yarn.GridPos = node.gridPosition;
            yarn.Layer = node.layer;

            _activeYarns.Add(yarn);
        }

        UpdateAllYarnsInteractability();
        UpdateAllYarnsState();
    }

    public bool IsYarnSelectable(YarnObject targetYarn)
    {
        foreach (var yarn in _activeYarns)
        {
            if (yarn == targetYarn) continue;

            if (yarn.GridPos.x == targetYarn.GridPos.x && yarn.GridPos.y == targetYarn.GridPos.y + 1)
            {
                return false;
            }
        }
        
        return true; 
    }

    public void UpdateAllYarnsInteractability()
    {
        foreach (var yarn in _activeYarns)
        {
            bool isFree = IsYarnSelectable(yarn);
            yarn.SetInteractable(isFree);
        }
    }
    private void UpdateAllYarnsState()
    {
        foreach (var yarn in _activeYarns)
        {
            bool isFree = IsYarnSelectable(yarn);
            yarn.SetInteractableState(isFree); 
        }
    }

    public void OnYarnRemoved(YarnObject removedYarn)
    {
        _activeYarns.Remove(removedYarn);
        UpdateAllYarnsInteractability(); 
        UpdateAllYarnsState();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("currentLevelIndex", currentLevelIndex);
    }
    
    private void IncreaseLevelIndex()
    {
        currentLevelIndex++;
        LeaderboardManager.Instance.SubmitLevelScore(currentLevelIndex);
        OnLevelIndexChanged?.Invoke(currentLevelIndex);
    }
    
    [ContextMenu("Reset Level Index To 1")]
    public void ResetLevelIndex()
    {
        PlayerPrefs.SetInt("currentLevelIndex", 1);
    }
}