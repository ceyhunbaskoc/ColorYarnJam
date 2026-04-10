using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    [Header("Economy Settings")]
    [SerializeField] private int money=100;
    [SerializeField] private int maxHeartCount = 5;
    [SerializeField] private int currentHeartCount;
    [SerializeField] private int openExtraSlotCost = 100;

    [Header("Heart Timer Settings")]
    [SerializeField] private float timeToRestoreHeart = 1800f; 
    private float _currentHeartTimer;

    [Header("Dependencies")]
    [SerializeField] private MahjongBoardManager mahjongBoardManager;
    [SerializeField] private GameManager gameManager;
    
    public event Action NotEnoughMoney;
    public event Action NotEnoughHeart;
    
    public event Action<int> OnHeartCountChanged; 
    public event Action<string> OnHeartTimerUpdated; 
    public event Action<int> OnMoneyChanged;
    public event Action OnSuccessfulSlotOpen;

    private void Awake()
    {
        LoadEconomyData();
    }

    private void Start()
    {
        OnMoneyChanged?.Invoke(money);
        OnHeartCountChanged?.Invoke(currentHeartCount);

        gameManager.OnLevelCompleted += RewardLevelMoney;
        gameManager.OnGameOver += LoseHeart;
    }
    
    public bool TryOpenNewSlotWithMoney()
    {
        if (Money < openExtraSlotCost)
        {
            NotEnoughMoney?.Invoke();
            return false;
        }
        if (TrySpendMoney(openExtraSlotCost))
        {
            OnMoneyChanged?.Invoke(money);
            OnSuccessfulSlotOpen?.Invoke();
            return true;
        }
        return false;
    }

    private void Update()
    {
        HandleHeartTimer();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnLevelCompleted -= RewardLevelMoney;
            gameManager.OnGameOver -= LoseHeart;
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) SaveEconomyData();
        else LoadEconomyData();
    }

    private void OnApplicationQuit()
    {
        SaveEconomyData();
    }
    public int Money
    {
        get { return money; }
        private set 
        { 
            money = Mathf.Max(0, value); 
            OnMoneyChanged?.Invoke(money);
        }
    }

    public int HeartCount
    {
        get { return currentHeartCount; }
        private set 
        { 
            currentHeartCount = Mathf.Clamp(value, 0, maxHeartCount); 
            OnHeartCountChanged?.Invoke(currentHeartCount);
        }
    }
    private void HandleHeartTimer()
    {
        if (HeartCount < maxHeartCount)
        {
            _currentHeartTimer -= Time.deltaTime;

            if (_currentHeartTimer <= 0)
            {
                AddHeart(1);
                _currentHeartTimer = timeToRestoreHeart;
            }

            TimeSpan time = TimeSpan.FromSeconds(_currentHeartTimer);
            OnHeartTimerUpdated?.Invoke(time.ToString(@"mm\:ss"));
        }
        else
        {
            OnHeartTimerUpdated?.Invoke("FULL");
        }
    }

    private void RewardLevelMoney()
    {
        int levelReward = mahjongBoardManager.currentLevel.levelReward;
        Money += levelReward;
    }

    public bool TrySpendMoney(int amount)
    {
        if (Money >= amount)
        {
            Money -= amount;
            return true;
        }
        
        Debug.Log("Not enough money");
        NotEnoughMoney?.Invoke();
        return false;
    }

    private void LoseHeart()
    {
        if (HeartCount > 0)
        {
            if (HeartCount == maxHeartCount)
            {
                _currentHeartTimer = timeToRestoreHeart;
            }
            HeartCount--;
        }
    }

    public void AddHeart(int amount)
    {
        HeartCount += amount;
    }

    public bool HasEnoughHeart()
    {
        if (HeartCount > 0)
            return true;

        NotEnoughHeart?.Invoke();
        return false;
    }

    private void SaveEconomyData()
    {
        PlayerPrefs.SetInt("SavedMoney", Money);
        PlayerPrefs.SetInt("SavedHeartCount", HeartCount);
        PlayerPrefs.SetFloat("SavedHeartTimer", _currentHeartTimer);
        PlayerPrefs.SetString("LastQuitTime", DateTime.Now.ToString());
        PlayerPrefs.Save();
    }

    private void LoadEconomyData()
    {
        money = PlayerPrefs.GetInt("SavedMoney", 0);
        currentHeartCount = PlayerPrefs.GetInt("SavedHeartCount", maxHeartCount);
        _currentHeartTimer = PlayerPrefs.GetFloat("SavedHeartTimer", timeToRestoreHeart);

        string lastQuitTimeStr = PlayerPrefs.GetString("LastQuitTime", "");

        if (!string.IsNullOrEmpty(lastQuitTimeStr))
        {
            DateTime lastQuitTime;
            if (DateTime.TryParse(lastQuitTimeStr, out lastQuitTime))
            {
                double secondsPassed = (DateTime.Now - lastQuitTime).TotalSeconds;

                if (currentHeartCount < maxHeartCount)
                {
                    _currentHeartTimer -= (float)secondsPassed;

                    while (_currentHeartTimer <= 0 && currentHeartCount < maxHeartCount)
                    {
                        currentHeartCount++;
                        _currentHeartTimer += timeToRestoreHeart;
                    }

                    if (currentHeartCount == maxHeartCount)
                    {
                        _currentHeartTimer = timeToRestoreHeart;
                    }
                }
            }
        }
    }
    
    public void AddMoney(int amount)
    {
        Money += amount;
    }

    [ContextMenu("Reset Economy and Heart Stats To Default")]
    public void ResetStats()
    {
        PlayerPrefs.SetInt("SavedMoney", 100);
        PlayerPrefs.SetInt("SavedHeartCount", maxHeartCount);
        PlayerPrefs.SetFloat("SavedHeartTimer", timeToRestoreHeart);
        PlayerPrefs.SetString("LastQuitTime", "");
    }
    
    [ContextMenu("Set Test Values")]
    public void SetTestStats()
    {
        PlayerPrefs.SetInt("SavedMoney", 10);
        PlayerPrefs.SetInt("SavedHeartCount", 1);
        PlayerPrefs.SetFloat("SavedHeartTimer", timeToRestoreHeart);
        PlayerPrefs.SetString("LastQuitTime", "");
    }
}