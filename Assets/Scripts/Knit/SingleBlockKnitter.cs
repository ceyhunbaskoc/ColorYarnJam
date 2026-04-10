using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class SingleBlockKnitter : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridX = 5;
    public int gridY = 5; 
    
    public int CurrentStitch => _currentStitch;
    
    private int _reservedStitchCount = 0;

    private int _currentStitch = 0;
    private int _deletedRows = 0;
    
    private Renderer _renderer;
    private MaterialPropertyBlock _mpb;
    
    private Color _blockColor; 
    
    private static Dictionary<GameObject, ParticleScript> _particleCache = new Dictionary<GameObject, ParticleScript>();

    public bool IsCompleted => _currentStitch >= (gridX * gridY);
    
    public int ReserveStitches(int amount)
    {
        int start = _reservedStitchCount;
        _reservedStitchCount += amount;
        return start;
    }

    public void SetupBlock(Color color, int heightUnit)
    {
        _blockColor = color;
        
        _currentStitch = 0;
        _deletedRows = 0;
        _reservedStitchCount = 0;
        
        _renderer = GetComponent<Renderer>();
        _mpb = new MaterialPropertyBlock();
        
        gridY = heightUnit * 5; 
        
        _mpb.SetVector("_BaseMap_ST", new Vector4(1, heightUnit, 0, 0)); 
        
        _mpb.SetVector("_MainTex_ST", new Vector4(1, heightUnit, 0, 0));

        _mpb.SetFloat("_GridX", gridX);
        _mpb.SetFloat("_GridY", gridY);
        _mpb.SetFloat("_CurrentStitch", 0);
        _mpb.SetFloat("_DeletedRows", 0);
        _mpb.SetColor("_BaseColor", color); 
        
        _renderer.SetPropertyBlock(_mpb);
    }

    public Vector3 GetStitchWorldPosition(int index)
    {
        if (index >= gridX * gridY) index = (gridX * gridY) - 1;

        int y = index / gridX;
        int x = index % gridX;

        if (y % 2 != 0) { x = (gridX - 1) - x; }

        float cellWidth = 1f / gridX; 
        float cellHeight = 1f / gridY;

        float localX = -0.5f + (cellWidth / 2f) + (x * cellWidth);
        float localY = -0.5f + (cellHeight / 2f) + (y * cellHeight);

        Vector3 worldPos = transform.TransformPoint(new Vector3(localX, localY, 0));
        worldPos.z -= 0.15f; 
        return worldPos;
    }

    public void UpdateStitchProgress(int index, float progress)
    {
        if (IsCompleted) return;

        if (index < _currentStitch) return;

        if (index > _currentStitch) 
        {
            for (int i = _currentStitch + 1; i <= index; i++)
            {
                if (i % gridX == 0)
                {
                    _deletedRows++;
                    
                    Vector3 spawnPos = transform.position;
                    spawnPos.y-=0.5f;
                    spawnPos.z -= 0.5f; 

                    GameObject popObj = PooledObjectManager.Instance.Spawn(PoolObjectType.BlockBreakEffect, spawnPos, Quaternion.identity, 1.5f);
                
                    if (popObj != null)
                    {
                        popObj.SetActive(true);
                    
                        ParticleScript popEffect;
                        if (!_particleCache.TryGetValue(popObj, out popEffect))
                        {
                            popEffect = popObj.GetComponent<ParticleScript>();
                            if (popEffect != null)
                            {
                                _particleCache.Add(popObj, popEffect);
                            }
                        }
                    
                        if (popEffect != null)
                        {
                            popEffect.SetParticleColor(_blockColor); 
                        }
                    }
                    float physicalRowHeight = transform.localScale.y / gridY / 0.835f; 
                    
                    KnitColumn parentColumn = transform.parent.GetComponent<KnitColumn>();
                    
                    if (parentColumn != null)
                    {
                        parentColumn.ShiftDownAbsolute(physicalRowHeight);
                    }
                    else
                    {
                        transform.parent.DOBlendableLocalMoveBy(new Vector3(0, -physicalRowHeight, 0), 0.3f).SetEase(Ease.OutBounce);
                    }
                }
            }
            _currentStitch = index;
        }

        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetFloat("_CurrentStitch", _currentStitch);
        _mpb.SetFloat("_StitchProgress", progress); 
        _mpb.SetFloat("_DeletedRows", _deletedRows);
        _renderer.SetPropertyBlock(_mpb);
    }
}