using System;
using UnityEngine;

[Serializable]
public class KnitBlock
{
    public YarnColor ColorType;
    
    public int RequiredYarnCount = 1; 
    
    public int CurrentFilledCount = 0;

    public bool IsCompleted => CurrentFilledCount >= RequiredYarnCount;
}
