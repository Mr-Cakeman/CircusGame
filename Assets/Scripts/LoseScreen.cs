using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LoseScreen : MonoBehaviour
{
    public TextMeshProUGUI statText;
    public void SetStats(int day, int[] show)
    {
        statText.text = "YOU SURVIVED FOR " + day + (day > 1 ? " DAYS\n" : " DAY\n") +
        "YOUR BEST SHOW WAS ON DAY " + show[0] + ":\n" +
        "\n-HYPE EARNED: " + show[1] +
        "\n-MONEY EARNT: " + show[2];
    }
}
