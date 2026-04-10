using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Revive,
        GameOver,
        Completed
    }
    
    public GameState PreviousState { get; private set; }
    public GameState CurrentState { get; private set; }

    public event Action<GameState> OnGameStateChanged;
    public event Action OnGameStarted;
    public event Action OnGameOver;
    public event Action OnReviveUsed;
    public event Action OnRestartGame;
    public event Action OnNextLevel;
    public event Action OnReturnToMenu;
    public event Action OnLevelCompleted;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        
        QualitySettings.vSyncCount = 0;
    }

    private void Start()
    {
        ChangeState(GameState.MainMenu);
    }
    
    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;
        
        PreviousState = CurrentState;
        CurrentState = newState;
        
        if (PreviousState == GameState.Revive && newState == GameState.Playing)
            _blackPanelAnimation(OnReviveUsed);
        if (PreviousState == GameState.GameOver && newState == GameState.Playing)
            _blackPanelAnimation(OnRestartGame);
        if (PreviousState == GameState.Completed && newState == GameState.Playing)
            _blackPanelAnimation(OnNextLevel);
        if(PreviousState==GameState.Completed&&newState==GameState.MainMenu)
            _blackPanelAnimation(OnReturnToMenu);
        if (PreviousState == GameState.MainMenu && newState == GameState.Playing)
            _blackPanelAnimation(OnGameStarted);
        if(PreviousState ==GameState.Playing&& newState == GameState.Completed)
            OnLevelCompleted?.Invoke();
        if(PreviousState ==GameState.Playing&& newState == GameState.Revive)
            OnGameOver?.Invoke();

        OnGameStateChanged?.Invoke(newState);
    }

    private void _blackPanelAnimation(Action onComplete)
    {
        BlackPanelManager.Instance.FadeOut(() =>
        {
            onComplete?.Invoke();
            BlackPanelManager.Instance.FadeIn();
        });
    }
    
    public void TriggerRestart()
    {
        OnRestartGame?.Invoke();
    }
    
    private void ResumeGameLogic()
    {
        OnReviveUsed?.Invoke();
    }
}
