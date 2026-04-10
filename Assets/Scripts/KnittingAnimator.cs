using UnityEngine;
using DG.Tweening;

public class KnittingAnimator : MonoBehaviour
{
    [Header("Settings")]
    public float timePerStitch = 0.05f; 
    public float yarnThickness = 0.15f;
    public Material yarnMaterial; 

    public void StartKnittingRoutine(YarnObject yarnBall, SingleBlockKnitter targetBlock, int stitchesToKnit, System.Action onComplete)
    {
        LineRenderer line = SetupLineRenderer(yarnBall);
        yarnBall.transform.DOScale(Vector3.zero, stitchesToKnit * timePerStitch).SetEase(Ease.Linear);

        int startStitch = targetBlock.ReserveStitches(stitchesToKnit);
        int endStitch = startStitch + stitchesToKnit;

        DOVirtual.Float(startStitch, endStitch, stitchesToKnit * timePerStitch, (t) => 
        {
            if (yarnBall == null) return;

            int currentIndex = Mathf.FloorToInt(t);
            float stitchProgress = t - currentIndex; 

            targetBlock.UpdateStitchProgress(currentIndex, stitchProgress);

            Vector3 currentPos = targetBlock.GetStitchWorldPosition(currentIndex);
            Vector3 nextPos = targetBlock.GetStitchWorldPosition(currentIndex + 1); 
            
            Vector3 endPos = Vector3.Lerp(currentPos, nextPos, stitchProgress);
            Vector3 startPos = yarnBall.transform.position;

            Vector3 midPoint = (startPos + endPos) / 2f;
            midPoint.y -= 0.5f; 
            midPoint.z -= 0.2f;

            for (int j = 0; j < 15; j++)
            {
                float curveT = j / 14f;
                Vector3 curvePos = Mathf.Pow(1 - curveT, 2) * startPos + 
                                   2 * (1 - curveT) * curveT * midPoint + 
                                   Mathf.Pow(curveT, 2) * endPos;
                line.SetPosition(j, curvePos);
            }
        })
        .SetEase(Ease.Linear)
        .OnComplete(() => 
        {
            if (yarnBall != null)
            {
                yarnBall.PopAndReturnToPool();
            }
            onComplete?.Invoke();
        });
    }

    private LineRenderer SetupLineRenderer(YarnObject yarn)
    {
        LineRenderer line = yarn.GetComponent<LineRenderer>();
        if (line == null) line = yarn.gameObject.AddComponent<LineRenderer>();
        line.startWidth = yarnThickness;
        line.endWidth = yarnThickness;
        line.positionCount = 15;
        line.useWorldSpace = true;
        
        if (yarnMaterial != null) 
        {
            line.material = new Material(yarnMaterial); 
            Renderer yarnRenderer = yarn.GetComponentInChildren<Renderer>();
            
            if (yarnRenderer != null)
            {
                Color yarnColor = Color.white;
                
                MaterialPropertyBlock mpb = new MaterialPropertyBlock();
                yarnRenderer.GetPropertyBlock(mpb);
                
                if (mpb.HasColor("_BaseColor")) 
                    yarnColor = mpb.GetColor("_BaseColor");
                else if (mpb.HasColor("_Color")) 
                    yarnColor = mpb.GetColor("_Color");
                
                else if (yarnRenderer.material.HasProperty("_BaseColor")) 
                    yarnColor = yarnRenderer.material.GetColor("_BaseColor");
                
                else 
                    yarnColor = yarnRenderer.material.color;

                line.material.SetColor("_BaseColor", yarnColor); 
                line.material.SetColor("_Color", yarnColor);     
                
                line.startColor = yarnColor;
                line.endColor = yarnColor;
            }
        }
        
        line.textureMode = LineTextureMode.Tile; 
        return line;
    }
}