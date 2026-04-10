using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Mixer")]
    public AudioMixer audioMixer;

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;
    public AudioSource knitSource;

    [Header("Clips")]
    public AudioClip yarnTapClip;
    public AudioClip yarnPopClip;
    public AudioClip knitClip;
    public AudioClip clickClip;
    public AudioClip completeClip;
    public AudioClip gameOverClip;
    public AudioClip warningClip;

    [Header("Background Clips")] 
    public AudioClip BgClip;
    
    private float _lastMusicVol = 0.75f;
    private float _lastSFXVol = 0.75f;
    

    void OnAnyButtonClicked(Button clickedButton)
    {
        PlayClick();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayYarnTap() => PlaySFX(yarnTapClip);
    public void PlayClick() => PlaySFX(clickClip);
    public void PlayYarnPop() => PlaySFX(yarnPopClip);
    public void PlayComplete() => PlaySFX(completeClip);
    public void PlayWarning() => PlaySFX(warningClip);
    public void PlayGameOver() => PlaySFX(gameOverClip);
    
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

    private void Start()
    {
        _lastMusicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        _lastSFXVol = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        SetMusicVolume(_lastMusicVol);
        SetSFXVolume(_lastSFXVol);

        PlayBGM(BgClip);
    }

    public void SetMusicVolume(float volume)
    {
        if (volume < 0.0001f) volume = 0.0001f;

        audioMixer.SetFloat("MusicVolume", Mathf.Log10(volume) * 20);
        
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save(); 
    }

    public void SetSFXVolume(float volume)
    {
        if (volume < 0.0001f) volume = 0.0001f;

        audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
        
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    public void ToggleMusic(bool isOn)
    {
        if (isOn)
        {
            float volToRestore = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
            if(volToRestore < 0.01f) volToRestore = 0.75f;
            
            SetMusicVolume(volToRestore);
        }
        else
        {
            audioMixer.SetFloat("MusicVolume", -80f);
        }
    }

    public void ToggleSFX(bool isOn)
    {
        if (isOn)
        {
            float volToRestore = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
            if (volToRestore < 0.01f) volToRestore = 0.75f;
            SetSFXVolume(volToRestore);
        }
        else
        {
            audioMixer.SetFloat("SFXVolume", -80f);
        }
    }

    public void PlayKnitLoop()
    {
        if (!knitSource.isPlaying)
        {
            knitSource.clip = knitClip;
            knitSource.loop = true;
            knitSource.Play();
        }
    }

    public void StopKnitLoop()
    {
        if (knitSource.isPlaying)
        {
            knitSource.Stop();
        }
    }
    public void PlayBGM(AudioClip bgmClip)
    {
        if (bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }
}
