using UnityEngine;
using TMPro;

public class LeaderboardEntryUI : MonoBehaviour
{
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;

    public void Setup(int rank, string playerName, int level)
    {
        rankText.text = rank.ToString();

        string displayName = playerName.Split('#')[0];
        nameText.text = displayName;

        levelText.text = level.ToString();
    }
}