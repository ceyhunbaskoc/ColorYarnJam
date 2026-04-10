using UnityEngine;

/// <summary>
/// Component automatically added to every object taken from the pool
/// </summary>
public class PooledObject : MonoBehaviour
{
    [HideInInspector] public PoolObjectType poolType;
    
    private ParticleSystem cachedParticleSystem;
    private bool hasParticleSystem;
    private bool isInitialized;
    
    // Lifetime tracking
    private float lifetime;
    private bool useLifetime;
    private bool isActive;

    private void Initialize()
    {
        if (isInitialized) return;
        
        cachedParticleSystem = GetComponent<ParticleSystem>();
        hasParticleSystem = cachedParticleSystem != null;
        
        // If there is a ParticleSystem, optimize its settings
        if (hasParticleSystem)
        {
            var main = cachedParticleSystem.main;
            main.stopAction = ParticleSystemStopAction.Disable;
        }
        
        isInitialized = true;
    }

    /// <summary>
    /// activate the pooled object
    /// </summary>
    public void Activate(PoolObjectType type, float duration = 0f)
    {
        poolType = type;
        Initialize();
        
        isActive = true;

        if (hasParticleSystem)
        {
            // for particle systems
            cachedParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            cachedParticleSystem.Play();
            useLifetime = false;
        }
        else
        {
            lifetime = duration;
            useLifetime = duration > 0f;
        }
    }

    public bool ShouldReturn()
    {
        if (!isActive) return false;

        if (hasParticleSystem && !useLifetime)
        {
            // check particle system time
            return !cachedParticleSystem.IsAlive(true);
        }
        else if (useLifetime)
        {
            lifetime -= Time.deltaTime;
            return lifetime <= 0f;
        }

        return false;
    }

    public void ReturnToPool()
    {
        isActive = false;
        
        if (hasParticleSystem)
        {
            cachedParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        
        ObjectPooling.Instance.ReturnToPool(gameObject, poolType);
    }

    public void Deactivate()
    {
        if (isActive)
        {
            ReturnToPool();
        }
    }
    
    public void SetParticleColor(Color color)
    {
        // cachedParticleSystem zaten Initialize() metodunda doluyor.
        // Tekrar GetComponent yapmaya gerek yok!
        if (hasParticleSystem && cachedParticleSystem != null)
        {
            var main = cachedParticleSystem.main;
            main.startColor = color;
        }
    }
}