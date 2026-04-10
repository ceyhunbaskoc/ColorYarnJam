using System;
using System.Linq;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SlotManager slotManager;
    [SerializeField] private MahjongBoardManager mahjongBoardManager; 
    
    [Header("Raycast Settings")]
    [SerializeField] private LayerMask yarnLayer; 
    [SerializeField] private LayerMask slotLayer;
    
    [Header("New Board Architecture")]
    [SerializeField] private KnitBoardManager boardManager;
    [SerializeField] private KnittingAnimator knittingAnimator;

    public event Action OnLockedSlotClicked; 

    private Camera _mainCamera;
    private int _activeKnittingAnimations = 0;

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnRestartGame += ResetCounters;
            gameManager.OnGameStarted += ResetCounters;
            gameManager.OnGameOver += ResetCounters;
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnRestartGame -= ResetCounters;
            gameManager.OnGameStarted -= ResetCounters;
            gameManager.OnGameOver -= ResetCounters;
        }
    }

    private void Update()
    {
        if (gameManager.CurrentState != GameManager.GameState.Playing) return;
        
        if (Input.GetMouseButtonDown(0))
        {
            ProcessClick();
        }
    }

    private void ProcessClick()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, yarnLayer))
        {
            if (hit.collider.TryGetComponent(out YarnObject clickedYarn))
            {
                if (!clickedYarn.IsSelectable)
                {
                    return; 
                }

                HandleYarnSelection(clickedYarn);
                return;
            }
        }

        if (Physics.Raycast(ray, out RaycastHit slotHit, 100f, slotLayer))
        {
            if (slotHit.collider.TryGetComponent(out SlotObject clickedSlot))
            {
                if (clickedSlot.IsLocked) 
                {
                    OnLockedSlotClicked?.Invoke();
                }
            }
        }
    }

    private void HandleYarnSelection(YarnObject yarn)
    {
        if (!slotManager.HasEmptySlot()) return; 

        yarn.DisableInteraction();
        
        if (HapticManager.Instance != null) HapticManager.Instance.PlayYarnHaptic();
        SoundManager.Instance.PlayYarnTap();

        if (mahjongBoardManager != null)
        {
            mahjongBoardManager.OnYarnRemoved(yarn);
        }

        slotManager.AddYarnToSlot(yarn, () => 
        {
            EvaluateSlotsForKnitting();
        });
    }

    private void EvaluateSlotsForKnitting()
    {
        if (boardManager == null || boardManager.IsBoardCompleted()) return;
        var neededColors = boardManager.GetCurrentlyNeededColors();
        if (neededColors.Count == 0) return;

        YarnObject matchingYarn = slotManager.GetFirstMatchingYarn(neededColors);

        if (matchingYarn != null)
        {
            slotManager.RemoveYarnFromLogicList(matchingYarn);
            matchingYarn.SetSettledInSlot(false);

            int physicalSlotIndex = matchingYarn.AssignedSlotIndex;

            KnitColumn targetColumn = boardManager.TryGetColumnForColor(matchingYarn.ColorType);

            if (targetColumn != null)
            {
                SingleBlockKnitter targetKnitter = targetColumn.GetActiveKnitter();
                int stitchesInOneBall = 25; 
                
                targetColumn.IncrementProgress(stitchesInOneBall);

                _activeKnittingAnimations++;

                if (_activeKnittingAnimations == 1 && HapticManager.Instance != null)
                {
                    HapticManager.Instance.StartKnitHaptic();
                }
                SoundManager.Instance.PlayKnitLoop();

                knittingAnimator.StartKnittingRoutine(matchingYarn, targetKnitter, stitchesInOneBall, () =>
                {
                    slotManager.ReleaseSlot(physicalSlotIndex);
                    _activeKnittingAnimations--;
                
                    if (_activeKnittingAnimations == 0 && HapticManager.Instance != null)
                    {
                        HapticManager.Instance.StopKnitHaptic();
                    }
                    SoundManager.Instance.StopKnitLoop();

                    if (boardManager.IsBoardCompleted() && _activeKnittingAnimations == 0)
                    {
                        gameManager.ChangeState(GameManager.GameState.Completed);
                        SoundManager.Instance.PlayComplete();
                    }
                    else
                    {
                        EvaluateSlotsForKnitting();
                    }
                });
            }
        }
    }
    
    private void ResetCounters()
    {
        _activeKnittingAnimations = 0;
    }
}