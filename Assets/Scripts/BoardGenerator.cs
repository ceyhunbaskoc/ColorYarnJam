using UnityEngine;
using System.Collections.Generic;
using MoreMountains.Tools;

public class BoardGenerator : MonoBehaviour
{
    [Header("Level Data")]
    public GameLevelSO currentLevel;
    
    [Header("Background Settings")]
    public SpriteRenderer backgroundSprite; 
    public float extraPaddingX = 1.5f;

    public float extraPaddingY = 1.0f;

    public float columnSpacingX = 1.2f;
    
    private KnitBoardManager _boardManager;

    private Dictionary<GameObject, KnitColumn> _columnCache = new Dictionary<GameObject, KnitColumn>();
    private Dictionary<GameObject, SingleBlockKnitter> _knitterCache = new Dictionary<GameObject, SingleBlockKnitter>();

    private void Awake()
    {
        _boardManager = GetComponent<KnitBoardManager>();
    }

    public void BuildBoard()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject columnObj = transform.GetChild(i).gameObject;
            
            if (columnObj.activeSelf)
            {
                for (int j = columnObj.transform.childCount - 1; j >= 0; j--)
                {
                    GameObject blockObj = columnObj.transform.GetChild(j).gameObject;
                    if (blockObj.activeSelf)
                    {
                        PooledObjectManager.Instance.ReturnToPool(blockObj);
                    }
                }

                PooledObjectManager.Instance.ReturnToPool(columnObj);
            }
        }

        if (_boardManager != null) _boardManager.columns.Clear();

        if (currentLevel == null) return;

        float startX = -(currentLevel.Columns.Count - 1) * columnSpacingX / 2f;

        for (int i = 0; i < currentLevel.Columns.Count; i++)
        {
            KnitColumnData colData = currentLevel.Columns[i];
            
            Vector3 colPos = new Vector3(startX + (i * columnSpacingX), 0, 0);
            GameObject newCol = PooledObjectManager.Instance.Spawn(PoolObjectType.ColumnContainer, colPos, Quaternion.identity, transform);
            newCol.transform.localPosition = colPos;
            newCol.name = $"Column_{i}";

            KnitColumn knitColumnLogic;
            if (!_columnCache.TryGetValue(newCol, out knitColumnLogic))
            {
                knitColumnLogic = newCol.GetComponent<KnitColumn>();
                if (knitColumnLogic != null) _columnCache.Add(newCol, knitColumnLogic);
            }

            if (knitColumnLogic != null)
            {
                knitColumnLogic.blocks.Clear();
                knitColumnLogic.knitters.Clear(); 
                knitColumnLogic.ResetColumnState();
            }

            float currentYOffset = 0f; 

            foreach (var blockData in colData.Blocks)
            {
                GameObject blockObj = PooledObjectManager.Instance.Spawn(PoolObjectType.SingleKnitBlock, Vector3.zero, Quaternion.identity, newCol.transform);
                
                blockObj.transform.localScale = new Vector3(1, blockData.Height, 1);
                blockObj.transform.localPosition = new Vector3(0, currentYOffset + (blockData.Height / 2f), 0);
                
                currentYOffset += blockData.Height; 

                SingleBlockKnitter knitter;
                if (!_knitterCache.TryGetValue(blockObj, out knitter))
                {
                    knitter = blockObj.GetComponent<SingleBlockKnitter>();
                    if (knitter != null) _knitterCache.Add(blockObj, knitter);
                }

                if (knitter != null)
                {
                    knitter.SetupBlock(GetActualColor(blockData.ColorType), (int)blockData.Height);
                    if (knitColumnLogic != null) knitColumnLogic.knitters.Add(knitter);
                }

                KnitBlock logicBlock = new KnitBlock();
                logicBlock.ColorType = blockData.ColorType;
                logicBlock.RequiredYarnCount = (int)blockData.Height * 25; 
                logicBlock.CurrentFilledCount = 0;

                if (knitColumnLogic != null) knitColumnLogic.blocks.Add(logicBlock);
            }
            
            if (_boardManager != null && knitColumnLogic != null) 
            {
                _boardManager.columns.Add(knitColumnLogic);
            }
        }
        
        if (backgroundSprite != null && currentLevel.Columns.Count > 0)
        {
            float totalWidth = ((currentLevel.Columns.Count - 1) * columnSpacingX) + 1f + extraPaddingX;

            float maxColHeight = 0f;
            foreach (var col in currentLevel.Columns)
            {
                float currentColHeight = 0f;
                foreach (var block in col.Blocks)
                {
                    currentColHeight += block.Height; 
                }
                
                if (currentColHeight > maxColHeight) 
                {
                    maxColHeight = currentColHeight;
                }
            }

            float totalHeight = maxColHeight + extraPaddingY;
            backgroundSprite.size = new Vector2(totalWidth, totalHeight);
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
}