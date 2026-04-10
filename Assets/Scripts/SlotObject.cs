using UnityEngine;

public class SlotObject : MonoBehaviour
{
    [SerializeField] private GameObject lockedVisual;
    
    public bool IsLocked { get; private set; } = true;
    
    public void Unlock()
    {
        IsLocked = false;
        if (lockedVisual != null)
            lockedVisual.SetActive(false);
    }
    
    public void Lock()
    {
        IsLocked = true;
        if (lockedVisual != null)
            lockedVisual.SetActive(true);
    }
    
}
