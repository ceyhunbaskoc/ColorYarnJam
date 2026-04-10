using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; // Animasyon için ekledik

public class KnitColumn : MonoBehaviour
{
    public List<KnitBlock> blocks = new List<KnitBlock>();
    public List<SingleBlockKnitter> knitters = new List<SingleBlockKnitter>();

    private int _logicIndex = 0;
    
    private float _targetLocalY = 0f;
    private bool _isTargetSet = false;

    public YarnColor? GetNeededColor()
    {
        if (_logicIndex >= blocks.Count) return null;
        return blocks[_logicIndex].ColorType;
    }

    public SingleBlockKnitter GetActiveKnitter()
    {
        if (_logicIndex < knitters.Count) return knitters[_logicIndex];
        return null;
    }

    public void IncrementProgress(int amount)
    {
        if (_logicIndex >= blocks.Count) return;
        blocks[_logicIndex].CurrentFilledCount += amount;
        if (blocks[_logicIndex].IsCompleted) _logicIndex++;
    }
    
    public void ShiftDownAbsolute(float amount)
    {
        if (!_isTargetSet)
        {
            _targetLocalY = transform.localPosition.y;
            _isTargetSet = true;
        }
        
        _targetLocalY -= amount;
        
        transform.DOLocalMoveY(_targetLocalY, 0.3f).SetEase(Ease.OutBounce);
    }

    public void ResetColumnState()
    {
        _logicIndex = 0;
        _targetLocalY = 0f;
        _isTargetSet = false;
    }
    public bool IsColumnCompleted() => _logicIndex >= blocks.Count;
}