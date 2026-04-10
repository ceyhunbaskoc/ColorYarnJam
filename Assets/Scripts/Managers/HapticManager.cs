using System;
using Lofelt.NiceVibrations;
using UnityEngine;

public class HapticManager : MonoBehaviour
{
    public static HapticManager Instance;
    
    [Header("Haptics")] 
    [SerializeField] private HapticClip knitClip;
    [SerializeField] private HapticClip yarnClip;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        bool isVibrationEnabled = PlayerPrefs.GetInt("Vibration", 1) == 1;
        
        HapticController.hapticsEnabled = isVibrationEnabled;
    }
    public void ToggleVibration(bool isOn)
    {
        HapticController.hapticsEnabled = isOn;
    }

    public void PlayKnitHaptic()
    {
        if (knitClip != null) HapticController.Play(knitClip);
    }
    
    public void PlayYarnHaptic()
    {
        if (yarnClip != null) HapticController.Play(yarnClip);
        else HapticPatterns.PlayPreset(HapticPatterns.PresetType.LightImpact);
    }

    public void StartKnitHaptic()
    {
        if (knitClip != null)
        {
            HapticController.Loop(true);
            HapticController.Play(knitClip);
        }
    }

    public void StopKnitHaptic()
    {
        HapticController.Stop();
        HapticController.Loop(false);
    }
    
    public void PlayPopHaptic()
    {
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success); 
    }
}