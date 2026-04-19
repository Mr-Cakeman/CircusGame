using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CityView : MonoBehaviour
{
    public TextMeshProUGUI cityInfoText;
    public TextMeshProUGUI cityInfoShadow;
    public TextMeshProUGUI playerInfoText;
    public TextMeshProUGUI playerInfoShadow;

    List<string> cityNames = new List<string>() {"Small", "Medium", "Large", "Major", "Massive"};

    public void UpdateCityHUD(GameManager game)
    {
        var city = game.currentCity;
        var player = game.player;

        var preferredType = city.preferredType.ToString();
        var dislikedType = city.dislikedType.ToString();
        
        if (city.preferredType == Performer.Type.Animal_Handler)
            preferredType = "Animal Handler";
        
        else if (city.dislikedType == Performer.Type.Animal_Handler)
            dislikedType = "Animal Handler";
        
        string citySize = cityNames[city.citySize-1];

        cityInfoText.text = "City: " + city.name +
        "\nSize: " + citySize +
        "\nLikes: " + preferredType + "s" +
        "\nDislikes: " + dislikedType + "s";

        cityInfoShadow.text = cityInfoText.text;

        playerInfoText.text = "Day: " + game.day +
        "\nGold: " + player.money + "g" +
        "\nReputation: " + player.reputation;

        playerInfoShadow.text = playerInfoText.text;
    }
}
