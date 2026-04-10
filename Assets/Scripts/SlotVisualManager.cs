using UnityEngine;
using System.Collections.Generic;

public class SlotVisualManager : MonoBehaviour
{
    [Header("Slot Visuals")]
    [SerializeField] private List<SlotObject> slotObjects;
    
    [Header("Dependencies")]
    [SerializeField] private MahjongBoardManager boardManager; 
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EconomyManager economyManager;
    
    private void OnEnable()
    {
        if (boardManager != null)
        {
            boardManager.OnLevelLoaded += ResetSlotVisuals;
        }
        if(gameManager)
        {
            gameManager.OnReviveUsed += FindFirstLockedSlotAndUnlock;
        }
        if (economyManager != null)
        {
            economyManager.OnSuccessfulSlotOpen += FindFirstLockedSlotAndUnlock;
        }
    }
    
    private void OnDisable()
    {
        if (boardManager != null)
        {
            boardManager.OnLevelLoaded -= ResetSlotVisuals;
        }
        if(gameManager)
        {
            gameManager.OnReviveUsed -= FindFirstLockedSlotAndUnlock;
        }

        if (economyManager != null)
        {
            economyManager.OnSuccessfulSlotOpen -= FindFirstLockedSlotAndUnlock;
        }
    }
    
    private void ResetSlotVisuals()
    {
        int unlockedCount = 3;
        
        if (boardManager != null && boardManager.currentLevel != null)
        {
            unlockedCount = boardManager.currentLevel.StartingUnlockedSlots;
        }

        foreach (var slot in slotObjects)
        {
            if (unlockedCount > 0)
            {
                slot.Unlock();
                unlockedCount--;
            }
            else
            {
                slot.Lock();
            }
        }
    }
    
    private void FindFirstLockedSlotAndUnlock()
    {
        foreach (var slot in slotObjects)
        {
            if (slot.IsLocked)
            {
                slot.Unlock();
                return;
            }
        }
    }
}