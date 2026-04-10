using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject inGamePanel;
    
    [Header("UI Popups")]
    [SerializeField] private GameObject gameOverPopup;
    [SerializeField] private GameObject revivePopup;
    [SerializeField] private GameObject completedPopup;
    [SerializeField] private GameObject shopPopup;
    [SerializeField] private GameObject heartADPopup;
    [SerializeField] private GameObject buySlotPopup;
    
    private List<GameObject> _allPanels;
    private List<GameObject> _allPopups;
    
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button reviveContinueButton;
    [SerializeField] private Button reviveQuitButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button inGameRestartButton;
    [SerializeField] private Button gameOverButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button heartAdButton;
    [SerializeField] private Button heartNoButton;
    [SerializeField] private Button openSlotButton;
    
    [Header("Economy Buttons")]
    [SerializeField] private List<Button> economyAddButtons;
    
    [Header("Shop Buttons")]
    [SerializeField] private List<Button> buyHeartWithCoinsButton;
    
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI startButtonText;
    [SerializeField] private TextMeshProUGUI inGameLevelText;
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI completedRewardText;
    
    [Header("Economy Texts")]
    [SerializeField] private List<TextMeshProUGUI> moneyTexts;
    [SerializeField] private List<TextMeshProUGUI> heartCountTexts;
    [SerializeField] private List<TextMeshProUGUI> heartTimerTexts;

    [Header("Settings Elements")] 
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Toggle vibrationToggle;
    [Space]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [Space] 
    [SerializeField] private Image musicImage;
    [SerializeField] private Image sfxImage;
    [SerializeField] private Image vibrationImage;
    [Space]
    [SerializeField] private Sprite musicOnSprite;
    [SerializeField] private Sprite musicOffSprite;
    [SerializeField] private Sprite sfxOnSprite;
    [SerializeField] private Sprite sfxOffSprite;
    [SerializeField] private Sprite vibrationOnSprite;
    [SerializeField] private Sprite vibrationOffSprite;

    [Header("Dependencies")] 
    [SerializeField] private GameManager gameManager;
    [SerializeField] private MahjongBoardManager mahjongBoardManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private InteractionManager interactionManager;

    public event Action OnTryingNewSlotOpened;
    
    private bool _isRestarting = false;

    private void Awake()
    {
        _allPanels = new List<GameObject> 
        { 
            mainMenuPanel, 
            inGamePanel
        };
        _allPopups = new List<GameObject>
        {
            gameOverPopup,
            revivePopup,
            completedPopup,
            shopPopup,
            heartADPopup,
            buySlotPopup
        };
    }

    private void Start()
    {
        Button[] allButtons = FindObjectsOfType<Button>(true);

        foreach (Button btn in allButtons)
        {
            btn.onClick.AddListener(() => SoundManager.Instance.PlayClick());
        }
        musicVolumeSlider.onValueChanged.AddListener((val) => 
        {
            SoundManager.Instance.SetMusicVolume(val);
        });

        sfxVolumeSlider.onValueChanged.AddListener((val) => 
        {
            SoundManager.Instance.SetSFXVolume(val);
        });
        
        musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged);
        vibrationToggle.onValueChanged.AddListener(OnVibrationToggleChanged);
        
        bool isVibrationOn = PlayerPrefs.GetInt("Vibration", 1) == 1;
        vibrationToggle.isOn = isVibrationOn;
        vibrationImage.sprite = isVibrationOn ? vibrationOnSprite : vibrationOffSprite;
    }

    private void OnEnable()
    {
        if (mahjongBoardManager != null)
        {
            mahjongBoardManager.OnLevelIndexChanged += UpdateLevelTexts;
            mahjongBoardManager.OnLevelLoaded += UpdateDifficultyText;
            mahjongBoardManager.OnLevelLoaded += UnlockRestartButtons;

        }

        if (gameManager != null)
        {
            gameManager.OnGameStateChanged += HandleGameStateChanged;
            gameManager.OnLevelCompleted+= UpdateCompletedRewardText;
            gameManager.OnGameStarted += _showInGamePanel;
            gameManager.OnReturnToMenu += _showMainMenuPanel;
            gameManager.OnNextLevel += _showInGamePanel;
        }
        

        if (economyManager != null)
        {
            economyManager.NotEnoughMoney += NotEnoughMoney;
            economyManager.NotEnoughHeart += NotEnoughHeart;

            economyManager.OnHeartCountChanged += UpdateHeartCountTexts;
            economyManager.OnHeartTimerUpdated += UpdateHeartTimerTexts;
            economyManager.OnMoneyChanged += UpdateMoneyTexts;
        }
        if (interactionManager != null)
        {
            interactionManager.OnLockedSlotClicked += ShowBuySlotPopup;
        }
        
        RegisterButtons();
    }
    private void OnDisable()
    {
        if (mahjongBoardManager != null)
        {
            mahjongBoardManager.OnLevelIndexChanged -= UpdateLevelTexts;
            mahjongBoardManager.OnLevelLoaded -= UpdateDifficultyText;
            mahjongBoardManager.OnLevelLoaded -= UnlockRestartButtons;
        }

        if (gameManager != null)
        {
            gameManager.OnGameStateChanged -= HandleGameStateChanged;
            gameManager.OnLevelCompleted-= UpdateCompletedRewardText;
            gameManager.OnGameStarted -= _showInGamePanel;
            gameManager.OnReturnToMenu -= _showMainMenuPanel;
            gameManager.OnNextLevel -= _showInGamePanel;
            
        }
        if (economyManager != null)
        {
            economyManager.NotEnoughMoney -= NotEnoughMoney;
            economyManager.NotEnoughHeart -= NotEnoughHeart;
            
            economyManager.OnHeartCountChanged -= UpdateHeartCountTexts;
            economyManager.OnHeartTimerUpdated -= UpdateHeartTimerTexts;
            economyManager.OnMoneyChanged -= UpdateMoneyTexts;
        }
        if (interactionManager != null)
        {
            interactionManager.OnLockedSlotClicked -= ShowBuySlotPopup;
        }
        UnregisterButtons();
    }

    private void _showInGamePanel()
    {
        ShowPanel(inGamePanel);
    }
    private void _showMainMenuPanel()
    {
        ShowPanel(mainMenuPanel);
    }
    private void HandleGameStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Playing:
                if(gameManager.PreviousState != GameManager.GameState.MainMenu &&
                   gameManager.PreviousState != GameManager.GameState.Completed)
                    ShowPanel(inGamePanel);
                break;
            case GameManager.GameState.Revive:
                ShowPopup(revivePopup);
                break;
            case GameManager.GameState.GameOver:
                ShowPopup(gameOverPopup);
                break;
            case GameManager.GameState.Completed:
                ShowPopup(completedPopup);
                GameObject particle=PooledObjectManager.Instance.Spawn(PoolObjectType.UIConfettiShowerEffect, Vector3.zero, Quaternion.identity,completedPopup.transform,4f);
                RectTransform rt = particle.GetComponent<RectTransform>();
                if (rt != null)
                    rt.anchoredPosition = new Vector3(0f, 1100f, 0f);
                GameObject particle2=PooledObjectManager.Instance.Spawn(PoolObjectType.UIFireworkParticle, Vector3.zero, Quaternion.identity,completedPopup.transform,4f);
                RectTransform rt2 = particle2.GetComponent<RectTransform>();
                if (rt2 != null)
                    rt2.anchoredPosition = Vector3.zero;
                break;
        }
    }
    
    #region Settings Elements Functions
    
    void OnMusicToggleChanged(bool isOn)
    {
        if (isOn)
        {
            musicImage.sprite = musicOnSprite;
            musicVolumeSlider.interactable = true;
            
            float savedVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
            musicVolumeSlider.value = savedVol; 
            SoundManager.Instance.SetMusicVolume(savedVol);
        }
        else
        {
            musicImage.sprite = musicOffSprite;
            musicVolumeSlider.interactable = false;
            
            SoundManager.Instance.ToggleMusic(false);
        }
        
        PlayerPrefs.SetInt("MusicEnabled", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    void OnSFXToggleChanged(bool isOn)
    {
        if (isOn)
        {
            sfxImage.sprite = sfxOnSprite;
            sfxVolumeSlider.interactable = true;
            
            float savedVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
            sfxVolumeSlider.value = savedVol;
            SoundManager.Instance.SetSFXVolume(savedVol);
        }
        else
        {
            sfxImage.sprite = sfxOffSprite;
            sfxVolumeSlider.interactable = false;
            SoundManager.Instance.ToggleSFX(false);
        }
        
        PlayerPrefs.SetInt("SFXEnabled", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    
    void OnVibrationToggleChanged(bool isOn)
    {
        vibrationImage.sprite = isOn ? vibrationOnSprite : vibrationOffSprite;
        
        PlayerPrefs.SetInt("Vibration", isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (HapticManager.Instance != null)
        {
            HapticManager.Instance.ToggleVibration(isOn);
        }
    }
    
    #endregion

    /// <summary>
    /// Close all panels and open only the target panel.
    /// </summary>
    /// <param name="targetPanel"></param>
    private void ShowPanel(GameObject targetPanel)
    {
        foreach (var panel in _allPanels)
        {
            if (panel != null)
            {
                panel.SetActive(panel == targetPanel);
            }
        }
        foreach (var popup in _allPopups)
        {
            if (popup != null)
            {
                popup.SetActive(false);
            }
        }
    }
    
    private void ShowPopup(GameObject popupToShow)
    {
        foreach (var popup in _allPopups)
        {
            if (popup != null)
            {
                popup.SetActive(popup == popupToShow);
            }
        }
    }
    
    private void ShowSpecificPopup(GameObject popupToShow)
    {
        if (popupToShow != null)
        {
            popupToShow.SetActive(true);
        }
    }

    public void CloseAllPopups()
    {
        foreach (var popup in _allPopups)
        {
           popup.SetActive(false); 
        }
    }
    
    #region Button Registrations & Actions

    private void RegisterButtons()
    {
        startButton.onClick.AddListener(OnStartClicked);
        reviveContinueButton.onClick.AddListener(OnContinueClicked);
        reviveQuitButton.onClick.AddListener(OnQuitToGameOverClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        inGameRestartButton.onClick.AddListener(OnRestartClicked);
        gameOverButton.onClick.AddListener(OnReturnMainMenuClicked);
        nextLevelButton.onClick.AddListener(OnCompletedNextLevelClicked);
        mainMenuButton.onClick.AddListener(OnReturnMainMenuClicked);
        heartNoButton.onClick.AddListener(OnReturnMainMenuClicked);
        heartAdButton.onClick.AddListener(OnWatchHeartAdClicked);
        openSlotButton.onClick.AddListener(OnBuySlotButtonClicked);
        foreach (var button in buyHeartWithCoinsButton)
        {
            button.onClick.AddListener(OnBuyHeartWithCoinsClicked);
        }

        foreach (var button in economyAddButtons)
        {
            button.onClick.AddListener(OnClickedAddButton);
        }
    }

    private void UnregisterButtons()
    {
        startButton.onClick.RemoveListener(OnStartClicked);
        reviveContinueButton.onClick.RemoveListener(OnContinueClicked);
        reviveQuitButton.onClick.RemoveListener(OnQuitToGameOverClicked);
        restartButton.onClick.RemoveListener(OnRestartClicked);
        inGameRestartButton.onClick.RemoveListener(OnRestartClicked);
        gameOverButton.onClick.RemoveListener(OnReturnMainMenuClicked);
        nextLevelButton.onClick.RemoveListener(OnCompletedNextLevelClicked);
        mainMenuButton.onClick.RemoveListener(OnReturnMainMenuClicked);
        heartNoButton.onClick.RemoveListener(OnReturnMainMenuClicked);
        heartAdButton.onClick.RemoveListener(OnWatchHeartAdClicked);
        openSlotButton.onClick.RemoveListener(OnBuySlotButtonClicked);
        foreach (var button in buyHeartWithCoinsButton)
        {
            button.onClick.RemoveListener(OnBuyHeartWithCoinsClicked);
        }
        
        foreach (var button in economyAddButtons)
        {
            button.onClick.RemoveListener(OnClickedAddButton);
        }
    }
    
    private void OnBuySlotButtonClicked()
    {
        if (economyManager.TryOpenNewSlotWithMoney())
        {
            CloseAllPopups();
        }
    }
    
    private void OnBuyHeartWithCoinsClicked()
    {
        if (economyManager.HeartCount<5 && economyManager.TrySpendMoney(500)) 
        {
            economyManager.AddHeart(1);
        }
    }

    private void OnStartClicked()
    {
        if (economyManager.HasEnoughHeart())
        {
            gameManager.ChangeState(GameManager.GameState.Playing);
        }
    }
    private void ShowBuySlotPopup()
    {
        ShowSpecificPopup(buySlotPopup);
    }

    private void OnContinueClicked()
    {
        AdManager.Instance.ShowRewardedAd(() => 
        {
            gameManager.ChangeState(GameManager.GameState.Playing);
            CloseAllPopups();
        });
    }

    private void OnQuitToGameOverClicked()
    {
        gameManager.ChangeState(GameManager.GameState.GameOver);
        SoundManager.Instance.PlayGameOver();
    }

    private void OnRestartClicked()
    {
        if (inGameRestartButton != null) inGameRestartButton.interactable = false;
        if (restartButton != null) restartButton.interactable = false;

        gameManager.ChangeState(GameManager.GameState.Playing);
        gameManager.TriggerRestart();
    }

    private void UnlockRestartButtons()
    {
        Invoke(nameof(ExecuteUnlock), 0.5f);
    }
    private void OnReturnMainMenuClicked() => gameManager.ChangeState(GameManager.GameState.MainMenu);
    private void OnCompletedNextLevelClicked() => gameManager.ChangeState(GameManager.GameState.Playing);

    private void OnClickedAddButton()
    {
        ShowPopup(shopPopup);
    }
    
    #endregion
    
    private void UpdateLevelTexts(int levelIndex)
    {
        if (startButtonText != null)
        {
            startButtonText.text = $"Level {levelIndex}";
        }

        if (inGameLevelText != null)
        {
            inGameLevelText.text = $"Level {levelIndex}";
        }
    }
    
    private void UpdateDifficultyText()
    {
        if (mahjongBoardManager.currentLevel != null)
        {
            difficultyText.text = mahjongBoardManager.currentLevel.DifficultyName; 
            
            if (difficultyText.text == "Super Hard") difficultyText.color = new Color(0.4f, 0f, 0.5f);
            else if (difficultyText.text == "Hard") difficultyText.color = Color.red;
            else if (difficultyText.text == "Medium") difficultyText.color = Color.yellow;
            else difficultyText.color = Color.green;
        }
    }
    
    private void NotEnoughMoney()
    {
        ShowPopup(shopPopup);
    }

    private void NotEnoughHeart()
    {
        ShowPopup(heartADPopup);
    }
    
    private void UpdateHeartCountTexts(int heartCount)
    {
        foreach (var text in heartCountTexts)
        {
            text.text = heartCount.ToString();
        }
    }
    
    private void UpdateHeartTimerTexts(string timer)
    {
        foreach (var text in heartTimerTexts)
        {
            text.text = timer;
        }
    }
    
    private void UpdateMoneyTexts(int newMoney)
    {
        foreach (var text in moneyTexts)
        {
            text.text = newMoney.ToString();
        }
    }
    private void UpdateCompletedRewardText()
    {
        if (completedRewardText != null)
        {
            completedRewardText.text = mahjongBoardManager.currentLevel.levelReward.ToString();
        }
    }
    
    private void OnWatchHeartAdClicked()
    {
        AdManager.Instance.ShowRewardedAd(() => 
        {
            economyManager.AddHeart(1);
            CloseAllPopups();
        });
    }
        private void ExecuteUnlock()
            {
                if (inGameRestartButton != null) inGameRestartButton.interactable = true;
                if (restartButton != null) restartButton.interactable = true;
            }
    
}
