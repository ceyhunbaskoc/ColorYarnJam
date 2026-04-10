using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton manager that manages the lifecycle of all pooled objects.
/// </summary>
public class PooledObjectManager : MonoBehaviour
{
    public static PooledObjectManager Instance { get; private set; }
    
    // Active objects list
    private List<PooledObject> activeObjects = new List<PooledObject>(100);
    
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

    /// <summary>
    /// get object from pool and activate it
    /// </summary>
    public GameObject Spawn(PoolObjectType type, Vector3 position, Quaternion rotation, float lifetime = 0f)
    {
        GameObject obj = ObjectPooling.Instance.Get(type);
        if (obj == null) return null;

        obj.transform.SetPositionAndRotation(position, rotation);
        
        PooledObject pooledObj = obj.GetComponent<PooledObject>();
        if (pooledObj == null)
        {
            pooledObj = obj.AddComponent<PooledObject>();
        }
        
        pooledObj.Activate(type, lifetime);
        
        if (!activeObjects.Contains(pooledObj))
        {
            activeObjects.Add(pooledObj);
        }
        
        return obj;
    }
    public void GetActiveObjects(PoolObjectType type, List<GameObject> outList)
    {
        outList.Clear();

        foreach (PooledObject obj in activeObjects)
        {
            if (obj != null && obj.poolType == type)
            {
                outList.Add(obj.gameObject);
            }
        }
    }

    /// <summary>
    /// spawn with parent
    /// </summary>
    public GameObject Spawn(PoolObjectType type, Vector3 position, Quaternion rotation, Transform parent, float lifetime = 0f)
    {
        GameObject obj = Spawn(type, position, rotation, lifetime);
        if (obj != null)
        {
            obj.transform.SetParent(parent);
        }
        return obj;
    }

    /// <summary>
    /// Particle effect spawn
    /// </summary>
    public GameObject SpawnParticle(PoolObjectType type, Vector3 position, Quaternion rotation,Color? color = null)
    {
        GameObject obj = Spawn(type, position, rotation, 0f);

        if (obj != null && color.HasValue)
        {
            if(obj.TryGetComponent<PooledObject>(out PooledObject pooledScript))
            {
                pooledScript.SetParticleColor(color.Value);
            }
        }
        return obj;
    }

    private void LateUpdate()
    {
        for (int i = activeObjects.Count - 1; i >= 0; i--)
        {
            if (activeObjects[i] == null)
            {
                activeObjects.RemoveAt(i);
                continue;
            }

            if (activeObjects[i].ShouldReturn())
            {
                activeObjects[i].ReturnToPool();
                activeObjects.RemoveAt(i);
            }
        }
    }

    public void ReturnToPool(GameObject obj)
    {
        PooledObject pooledObj = obj.GetComponent<PooledObject>();
        if (pooledObj != null)
        {
            pooledObj.ReturnToPool();
            activeObjects.Remove(pooledObj);
        }
    }

    public void ReturnAllOfType(PoolObjectType type)
    {
        for (int i = activeObjects.Count - 1; i >= 0; i--)
        {
            if (activeObjects[i].poolType == type)
            {
                activeObjects[i].ReturnToPool();
                activeObjects.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// Debug: show active object count
    /// </summary>
    public int GetActiveCount() => activeObjects.Count;
}