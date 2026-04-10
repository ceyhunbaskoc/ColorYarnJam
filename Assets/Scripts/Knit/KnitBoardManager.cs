using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class KnitBoardManager : MonoBehaviour
{
    [Header("Board Columns")]
    public List<KnitColumn> columns = new List<KnitColumn>();

    public List<YarnColor> GetCurrentlyNeededColors()
    {
        List<YarnColor> neededColors = new List<YarnColor>();

        foreach (var column in columns)
        {
            YarnColor? color = column.GetNeededColor();
            if (color.HasValue && !neededColors.Contains(color.Value))
            {
                neededColors.Add(color.Value);
            }
        }
        return neededColors;
    }

    public KnitColumn TryGetColumnForColor(YarnColor color)
    {
        return columns.FirstOrDefault(c => c.GetNeededColor() == color);
    }

    public bool IsBoardCompleted()
    {
        return columns.All(c => c.IsColumnCompleted());
    }
}