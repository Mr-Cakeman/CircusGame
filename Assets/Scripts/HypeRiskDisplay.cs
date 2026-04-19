using System;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class HypeRiskDisplay : MonoBehaviour
{
    public TextMeshProUGUI hypeText;
    public Image hypeMeter;
    private int totalHype = 0;

    public TextMeshProUGUI riskText;
    public Image riskMeter;
    private int totalRisk = 0;
    public GameObject roundRiskDisplay;
    public Image riskMeterBelow;
    
    public Player player;
    public float changeSpeed = 1f;

    float totalHypeF = 0f;
    float totalRiskF = 0f;


    public void UpdateValues(GameManager gameManager)
    {
        var tempHype = 0;
        var tempRisk = 0;
        foreach (var performerEntry in player.performers)
        {
            if (performerEntry.Value.state == Performer.PerformerState.Active)
            {
                tempRisk += performerEntry.Value.riskLevel;
                tempHype += performerEntry.Value.hypeLevel;
            }
        }

        totalHype = tempHype;
        totalRisk = tempRisk;

        totalHypeF = Mathf.Lerp(totalHypeF, tempHype, changeSpeed * Time.deltaTime);;
        totalRiskF = Mathf.Lerp(totalRiskF, tempRisk, changeSpeed * Time.deltaTime);

        hypeText.text = "HYPE: " + Mathf.Round(totalHypeF);
        hypeMeter.fillAmount = Mathf.Lerp(hypeMeter.fillAmount, (float)totalHype/100, changeSpeed * Time.deltaTime);

        riskText.text = "RISK: " + Mathf.Round(totalRiskF);
        riskMeter.fillAmount = Mathf.Lerp(riskMeter.fillAmount, (float)totalRisk/100, changeSpeed * Time.deltaTime);

        if (totalRiskF <= gameManager.roundRisk)
            riskMeterBelow.fillAmount = riskMeter.fillAmount;
        
        else
            riskMeterBelow.fillAmount = (float)gameManager.roundRisk/100;

        roundRiskDisplay.transform.localPosition = new Vector3((float)gameManager.roundRisk/100*68, roundRiskDisplay.transform.localPosition.y, 0);
    }
}
