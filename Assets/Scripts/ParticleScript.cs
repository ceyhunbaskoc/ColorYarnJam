using UnityEngine;

public class ParticleScript : MonoBehaviour
{
    public float lifetime = 1f; 
    private ParticleSystem[] _allParticles;

    private void Awake()
    {
        _allParticles = GetComponentsInChildren<ParticleSystem>(true);
    }

    public void SetParticleColor(Color targetColor)
    {
        if (_allParticles == null || _allParticles.Length == 0)
        {
            _allParticles = GetComponentsInChildren<ParticleSystem>(true);
        }

        foreach (var ps in _allParticles)
        {
            ParticleSystem.MainModule mainModule = ps.main;
            mainModule.startColor = targetColor;
        }
    }
}