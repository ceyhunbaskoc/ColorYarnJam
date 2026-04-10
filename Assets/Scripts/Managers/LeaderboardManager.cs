using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using System.Threading.Tasks;
using TMPro;
using System.Collections.Generic;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    [Header("Leaderboard Settings")]
    private readonly string leaderboardId = "Color_Block_Jam_Leaderboard"; 

    [Header("UI References")]
    public GameObject nameInputPanel;
    public TMP_InputField nameInputField;
    public TextMeshProUGUI errorText;
    
    [Header("UI Feedback")]
    public GameObject loadingIndicator;
    
    [Header("Scroll Rect Setup")]
    public Transform contentTransform;
    public GameObject entryPrefab;
    
    [Header("Oyuncunun Kendi Sırası UI (Sabit Textler)")]
    public TextMeshProUGUI myRankText;
    public TextMeshProUGUI myNameText;
    public TextMeshProUGUI myLevelText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private async void Start()
    {
        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"Oyuncu giriş yaptı. ID: {AuthenticationService.Instance.PlayerId}");
        }

        CheckPlayerName();
    }

    private async void CheckPlayerName()
    {
        try
        {
            if (PlayerPrefs.GetInt("HasSetCustomName", 0) == 1)
            {
                nameInputPanel.SetActive(false);
                return; 
            }

            string cloudName = await AuthenticationService.Instance.GetPlayerNameAsync();
            
            if (!string.IsNullOrEmpty(cloudName))
            {
                nameInputField.text = cloudName.Split('#')[0]; 
            }

            nameInputPanel.SetActive(true);
        }
        catch (System.Exception e)
        {
            Debug.LogError("İsim alınırken hata oluştu: " + e.Message);
            nameInputPanel.SetActive(true);
        }
    }

    public async void SavePlayerNameButton()
    {
        if (errorText != null) errorText.text = "";

        string newName = nameInputField.text.Trim();

        if (newName.Length < 3)
        {
            if (errorText != null) errorText.text = "The name must have at least 3 characters!";
            SoundManager.Instance.PlayWarning();
            
            return;
        }

        if (newName.Contains(" "))
        {
            if (errorText != null) errorText.text = "There can be no spaces in the name!";
            SoundManager.Instance.PlayWarning();
            return;
        }
        try
        {
            await AuthenticationService.Instance.UpdatePlayerNameAsync(newName);
            PlayerPrefs.SetInt("HasSetCustomName", 1); 
            
            Debug.Log("Özel isim başarıyla kaydedildi: " + newName);
            nameInputPanel.SetActive(false); 

            SubmitLevelScore(1); 
        }
        catch (System.Exception e)
        {
            if (errorText != null) errorText.text = "Could not be saved! Try a different name.";
            SoundManager.Instance.PlayWarning();
            
            Debug.LogError("İsim kaydedilemedi: " + e.Message);
        }
    }

    public async void SubmitLevelScore(int currentLevelIndex)
    {
        if (!AuthenticationService.Instance.IsSignedIn) return;

        try
        {
            var scoreResponse = await LeaderboardsService.Instance.AddPlayerScoreAsync(leaderboardId, currentLevelIndex);
            Debug.Log($"Level {currentLevelIndex} başarıyla buluta gönderildi!");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Skor gönderilirken hata oluştu: " + e.Message);
        }
    }

    public async void FetchTopScores()
    {
        if (!AuthenticationService.Instance.IsSignedIn) return;

        if (loadingIndicator != null) loadingIndicator.SetActive(true);
        
        try
        {
            foreach (Transform child in contentTransform)
            {
                Destroy(child.gameObject);
            }

            var scoresResponse = await LeaderboardsService.Instance.GetScoresAsync(leaderboardId, new GetScoresOptions { Limit = 10 });
            
            foreach (var score in scoresResponse.Results)
            {
                if (score.PlayerId == AuthenticationService.Instance.PlayerId) continue; 

                GameObject newEntry = Instantiate(entryPrefab, contentTransform);
                
                if (newEntry.TryGetComponent(out LeaderboardEntryUI entryUI))
                {
                    entryUI.Setup(score.Rank + 1, score.PlayerName, (int)score.Score);
                }
            }
            
            try 
            {
                var myScore = await LeaderboardsService.Instance.GetPlayerScoreAsync(leaderboardId);
                
                if (myRankText != null)
                {
                    myRankText.text = (myScore.Rank + 1).ToString();
                    myNameText.text = myScore.PlayerName.Split('#')[0];
                    myLevelText.text = myScore.Score.ToString();
                }
            }
            catch (System.Exception)
            {
                if (myRankText != null)
                {
                    myRankText.text = "-";
                    myNameText.text = AuthenticationService.Instance.PlayerName.Split('#')[0];
                    myLevelText.text = "1";
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Tablo çekilemedi: " + e.Message);
        }
        finally
        {
            if (loadingIndicator != null) loadingIndicator.SetActive(false);
        }
    }
}