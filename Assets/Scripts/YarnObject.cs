using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using MoreMountains.Tools;

[RequireComponent(typeof(Collider))] 
public class YarnObject : MonoBehaviour
{
    [Header("Visual Feedback")]
    public GameObject outlineObject;
    public YarnColor ColorType;
    private Collider _collider;
    private Renderer _renderer;
    
    private Tween currentScaleTween;
    
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

    public bool IsSettledInSlot { get; private set; } 
    public int AssignedSlotIndex = -1;
    
    public Vector2Int GridPos { get; set; }
    public int Layer { get; set; }
    public bool IsSelectable { get; private set; } = true;

    private Color _originalColor;
    
    private static Dictionary<GameObject, ParticleScript> _particleCache = new Dictionary<GameObject, ParticleScript>();
    
    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _renderer = GetComponentInChildren<Renderer>();
    }

    public void SetInteractable(bool isInteractable)
    {
        IsSelectable = isInteractable;
    }

    public void DisableInteraction()
    {
        _collider.enabled = false;
    }

    public void MoveToSlot(Transform slotTransform, Action onArrived)
    {
        IsSettledInSlot = false; 
        
        SetOutlineActive(false);
        transform.DOKill(); 
        transform.DOJump(slotTransform.position, jumpPower: 2f, numJumps: 1, duration: 0.4f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => 
            {
                IsSettledInSlot = true; 
                DOVirtual.DelayedCall(0.05f, () => onArrived?.Invoke());
            });
    }

    public void SetColor(YarnColor color)
    {
        ColorType = color;

        _originalColor = GetActualColor(color);

        if (_renderer != null)
        {
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(mpb);
            mpb.SetColor(BaseColorID, _originalColor);
            _renderer.SetPropertyBlock(mpb);
        }
    }

    private Color GetActualColor(YarnColor color)
    {
        switch (color)
        {
            case YarnColor.Red: return Color.red;
            case YarnColor.Green: return Color.green;
            case YarnColor.Blue: return Color.blue;
            case YarnColor.Yellow: return Color.yellow;
            case YarnColor.Orange: return MMColors.Orange;
            case YarnColor.Purple: return MMColors.Purple;
            case YarnColor.Gray: return Color.gray;
            case YarnColor.DeepSkyBlue: return MMColors.DeepSkyBlue;
            default: return Color.white;
        }
    }
    
    public void SetSettledInSlot(bool settled)
    {
        IsSettledInSlot = settled;
    }
    
    public void SetInteractableState(bool isInteractable)
    {
        float targetScale = isInteractable ? 0.75f : 0.5f;

        currentScaleTween?.Kill();
        currentScaleTween = transform.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack);

        SetOutlineActive(isInteractable);
        
        SetBrightnessActive(isInteractable);
    }
    
    private void SetOutlineActive(bool active)
    {
        if (outlineObject != null)
        {
            outlineObject.SetActive(active);
        }
    }

    private void SetBrightnessActive(bool isInteractable)
    {
        if (_renderer == null) return;

        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        _renderer.GetPropertyBlock(mpb);

        if (isInteractable)
        {
            mpb.SetColor(BaseColorID, _originalColor); 
        }
        else
        {
            Color darkenedColor = _originalColor * 0.4f; 
            darkenedColor.a = 1f; 
            
            mpb.SetColor(BaseColorID, darkenedColor); 
        }

        _renderer.SetPropertyBlock(mpb);
    }
    
    public void PopAndReturnToPool()
    {
        transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack).OnComplete(() =>
        {
            GameObject popObj = PooledObjectManager.Instance.Spawn(PoolObjectType.YarnPopParticle, 
                new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z - 0.5f), 
                Quaternion.identity, 1.5f);
            HapticManager.Instance.PlayPopHaptic();
            SoundManager.Instance.PlayYarnPop();
            
            if (popObj == null)
            {
                Debug.LogError("Pool is null");
            }
            else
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
                    popEffect.SetParticleColor(_originalColor); 
                }
            }

            LineRenderer lr = GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.positionCount = 0;
            }

            if (_collider != null) 
            {
                _collider.enabled = true;
            }
            IsSelectable = true;
            IsSettledInSlot = false;
            AssignedSlotIndex = -1;

            transform.DOKill();
            
            transform.localScale = Vector3.one; 
            PooledObjectManager.Instance.ReturnToPool(gameObject);
        });
    }
    
    private void OnDisable()
    {
        LineRenderer lr = GetComponent<LineRenderer>();
        if (lr != null)
        {
            lr.positionCount = 0;
        }
        
        if (_collider != null) _collider.enabled = true; 
        IsSelectable = true;
        IsSettledInSlot = false;
        AssignedSlotIndex = -1;
        
        transform.DOKill();
    }
}