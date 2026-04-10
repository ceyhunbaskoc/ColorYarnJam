using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class SlotManager : MonoBehaviour
{
    [Header("Slot Settings")]
    public int defaultMaxCapacity = 3;
    [HideInInspector] public int MaxSlotCapacity;
    
    [SerializeField] private List<Transform> slotPoints; 
    
    [Header("Dependencies")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private KnitBoardManager boardManager;
    [SerializeField] private MahjongBoardManager mahjongBoardManager;
    [SerializeField] private EconomyManager economyManager;
    
    private List<YarnObject> _currentSlottedYarns = new List<YarnObject>();

    private bool[] _isSlotOccupied;

    private void Awake()
    {
        _isSlotOccupied = new bool[slotPoints.Count];
        MaxSlotCapacity = defaultMaxCapacity;
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnReviveUsed += IncreaseSlotCapacity;
            
            gameManager.OnRestartGame += ResetSlots;
            gameManager.OnGameStarted += ResetSlots;
            gameManager.OnNextLevel += ResetSlots;
        }
        if (mahjongBoardManager != null)
        {
            mahjongBoardManager.OnLevelLoaded += UpdateSlotCapacity;
        }

        if (economyManager != null)
        {
            economyManager.OnSuccessfulSlotOpen += IncreaseSlotCapacity;
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnReviveUsed -= IncreaseSlotCapacity; 
            gameManager.OnRestartGame -= ResetSlots;
            gameManager.OnGameStarted -= ResetSlots;
            gameManager.OnNextLevel -= ResetSlots;
        }
        if (mahjongBoardManager != null)
        {
            mahjongBoardManager.OnLevelLoaded -= UpdateSlotCapacity;
        }
        if(economyManager!= null)
        {
            economyManager.OnSuccessfulSlotOpen -= IncreaseSlotCapacity;
        }
    }

    private void ResetSlots()
    {
        foreach (var yarn in _currentSlottedYarns)
        {
            if (yarn != null)
            {
                yarn.transform.DOKill();
                PooledObjectManager.Instance.ReturnToPool(yarn.gameObject);
            }
        }
        
        _currentSlottedYarns.Clear();

        for (int i = 0; i < _isSlotOccupied.Length; i++)
        {
            _isSlotOccupied[i] = false;
        }
    }

    public bool HasEmptySlot()
    {
        for (int i = 0; i < MaxSlotCapacity; i++)
        {
            if (!_isSlotOccupied[i]) return true; 
        }
        return false;
    }

    public void AddYarnToSlot(YarnObject yarn, Action onArrivalCompleted)
    {
        int targetIndex = -1;
        for (int i = 0; i < MaxSlotCapacity; i++)
        {
            if (!_isSlotOccupied[i])
            {
                targetIndex = i;
                break;
            }
        }

        if (targetIndex == -1) return; 

        _isSlotOccupied[targetIndex] = true;
        yarn.AssignedSlotIndex = targetIndex;
        _currentSlottedYarns.Add(yarn);
        
        Transform targetTransform = slotPoints[targetIndex];
        yarn.MoveToSlot(targetTransform, () =>
        {
            CheckForDeadlock(); 
            onArrivalCompleted?.Invoke();
        });
    }

    public void ReleaseSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < _isSlotOccupied.Length)
        {
            _isSlotOccupied[slotIndex] = false; 
        }
    }

    public void RemoveYarnFromLogicList(YarnObject yarn)
    {
        if (_currentSlottedYarns.Contains(yarn))
        {
            _currentSlottedYarns.Remove(yarn);
        }
    }

    public YarnObject GetFirstMatchingYarn(List<YarnColor> neededColors)
    {
        return _currentSlottedYarns.FirstOrDefault(y => y.IsSettledInSlot && neededColors.Contains(y.ColorType));
    }

    private void CheckForDeadlock()
    {
        if (GetOccupiedCount() < MaxSlotCapacity) return;
    
        if (_currentSlottedYarns.Count < MaxSlotCapacity) 
        {
            return; 
        }
    
        if (boardManager == null) return;
        var neededColors = boardManager.GetCurrentlyNeededColors();
        bool hasValidMove = _currentSlottedYarns.Any(y => neededColors.Contains(y.ColorType));
    
        if (!hasValidMove)
        {
            Debug.LogWarning("DEADLOCK");
            gameManager.ChangeState(GameManager.GameState.Revive);
        }
    }

    private int GetOccupiedCount()
    {
        int count = 0;
        foreach (bool occupied in _isSlotOccupied) if (occupied) count++;
        return count;
    }
    
    private void IncreaseSlotCapacity()
    {
        MaxSlotCapacity++;
    }
    private void UpdateSlotCapacity()
    {
        MaxSlotCapacity = mahjongBoardManager.currentLevel.StartingUnlockedSlots;
    }
}