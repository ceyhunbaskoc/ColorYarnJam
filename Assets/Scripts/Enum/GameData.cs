using System;
using UnityEngine;
using DG.Tweening;
public enum YarnColor
{
    Red,
    Blue,
    Yellow,
    Green,
    Orange,
    Purple,
    Gray,
    DeepSkyBlue
}

[Serializable]
public class KnitLayer
{
    public string LayerName;      
    public YarnColor TargetColor; 
    
    public float KnitDuration = 1.5f; 
    
    [Header("Visuals")]
    public Renderer LayerRenderer; 
    
    private static readonly int FillAmountID = Shader.PropertyToID("_FillAmount"); 
    public bool IsCompleted { get; private set; }
    public bool IsKnitting { get; private set; }

    public void StartKnittingAuto(Action onComplete)
    {
        if (IsCompleted || IsKnitting) return;
        
        IsKnitting = true;

        DOVirtual.Float(0f, 1f, KnitDuration, (currentProgress) =>
            {
                if (LayerRenderer != null)
                {
                    LayerRenderer.material.SetFloat(FillAmountID, currentProgress);
                }
            })
            .SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                IsKnitting = false;
                IsCompleted = true;
                onComplete?.Invoke(); 
            });
    }
}