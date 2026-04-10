using System;
using DG.Tweening;
using UnityEngine;

public class BlackPanelManager : MonoBehaviour
{
    public static BlackPanelManager Instance { get; private set; }
    
    [Header("References")]
    [SerializeField] private CanvasGroup _fadeCanvasGroup;
    
    [Header("Settings")]
    [SerializeField] private float _fadeDuration = 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    private void Start()
    {
        _fadeCanvasGroup.alpha = 1f;
        _fadeCanvasGroup.blocksRaycasts = true;
        FadeIn();
    }
    
    public void FadeOut(Action onComplete = null)
    {
        _fadeCanvasGroup.blocksRaycasts = true; 
        _fadeCanvasGroup.DOFade(1f, _fadeDuration).OnComplete(() =>
        {
            onComplete?.Invoke();
        });
    }

    public void FadeIn(Action onComplete = null)
    {
        _fadeCanvasGroup.DOFade(0f, _fadeDuration).OnComplete(() =>
        {
            _fadeCanvasGroup.blocksRaycasts = false; 
            onComplete?.Invoke();
        });
    }
}
