using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShowPlayingManager : MonoBehaviour
{
    [Header("Card Areas")]
    public Transform cardHandArea;
    public Transform cardPlayedArea;
    public Transform cardFinishArea;
    public GameObject performerCardPrefab;

    [Header("UI")]
    public TextMeshProUGUI currentResultText;
    public TextMeshProUGUI totalHypeText;
    public Button continueButton;

    [Header("Timing")]
    public float showStartDelay = 1.5f;
    public float prePerformanceDelay = 1.0f;
    public float betweenPerformersDelay = 0.5f;
    public float preResultsDelay = 1.0f;

    private Player player;
    private GameManager gameManager;
    private City city;

    private List<Performer> activePerformers = new List<Performer>();
    private List<PerformerCard> cardObjects = new List<PerformerCard>();
    private List<Performer> completedPerformers = new List<Performer>();
    private List<Performer> failedPerformers = new List<Performer>();

    private int totalHype = 0;
    private int attendance = 0;

    public void InitializeShow(Player player, GameManager gameManager, City city)
    {
        this.player = player;
        this.gameManager = gameManager;
        this.city = city;

        activePerformers.Clear();
        completedPerformers.Clear();
        cardObjects.Clear();
        totalHype = 0;

        foreach (var entry in player.performers)
        {
            if (entry.Value.state == Performer.PerformerState.Active)
                activePerformers.Add(entry.Value.CreatePerformer());
        }

        attendance = player.AttendanceCalculator(city);

        // fancy simpel måde at sortere listen ud fra risk (peak stuff)
        activePerformers.Sort((a, b) => a.riskLevel.CompareTo(b.riskLevel));

        SpawnCards();
        UpdateRunningTotals();
        continueButton.interactable = false;

        if (activePerformers.Count == 0)
        {
            currentResultText.text = "No performers on stage!";
            continueButton.interactable = true;
            return;
        }

        StartCoroutine(RunShow());
    }

    void SpawnCards()
    {
        foreach (Transform child in cardHandArea)
        {
            Destroy(child.gameObject);
        }

        foreach (Transform child in cardFinishArea)
        {
            Destroy(child.gameObject);
        }

        cardObjects.Clear();

        foreach (var performer in activePerformers)
        {
            performer.state = Performer.PerformerState.Performing;

            var newPerformerCardPrefab = performerCardPrefab;
            newPerformerCardPrefab.GetComponent<PerformerCard>().performer = performer;

            var cardObj = Instantiate(newPerformerCardPrefab, cardHandArea.position, Quaternion.identity);
            cardObj.SetActive(false);

            var card = cardObj.GetComponent<PerformerCard>();
            card.canBeDragged = false;
            cardObj.transform.SetParent(cardHandArea);
            cardObj.transform.localScale = Vector3.one;

            cardObj.SetActive(true);
            
            cardObjects.Add(card);
        }
    }

    IEnumerator RunShow()
    {
        print(failedPerformers.Count);
        currentResultText.text = "The show is about to begin!";
        yield return new WaitForSeconds(showStartDelay);

        int performerStreak = 0;

        for (int i = 0; i < activePerformers.Count; i++)
        {
            var performer = activePerformers[i];
            var card = cardObjects[i];

            float modifier = 1f;
            if (gameManager.currentCity.preferredType == performer.type)
                modifier += 0.15f;
            else if (gameManager.currentCity.dislikedType == performer.type)
                modifier -= 0.15f;
            
            int hypeGenerated = player.ArtistHypeRiskCalculator(performer, gameManager.roundRisk, completedPerformers, modifier);
            bool success = hypeGenerated > 0;

            completedPerformers.Add(performer);
            totalHype += hypeGenerated;

            card.transform.SetParent(cardPlayedArea);
            cardPlayedArea.GetComponent<HorizontalContainer>().ScalePerformers();
            

            currentResultText.text = performer.name + " is performing...";
            yield return new WaitForSeconds(prePerformanceDelay);

            if (success)
            {
                performerStreak++;

                if (modifier > 1f)
                {
                    card.cardDisplay.Perform(success, performerStreak, 0);
                    currentResultText.text = performer.name + " performs excellently!\n+" + hypeGenerated + " Hype (City Bonus!)";

                    yield return new WaitForSeconds(0.5f);
                    card.cardDisplay.Perform(success, performerStreak, 1);
                }
                    
                else if (modifier < 1f)
                {
                    card.cardDisplay.Perform(success, performerStreak, -1);
                    currentResultText.text = performer.name + " performs poorly!\n+" + hypeGenerated + " Hype (City Malus!)";
                }

                else
                {
                    card.cardDisplay.Perform(success, performerStreak, 0);
                    currentResultText.text = performer.name + " performs successfully!\n+" + hypeGenerated + " Hype";
                }
            }
                
            else
            {
                card.cardDisplay.Perform(success, performerStreak, 0);
                performerStreak = 0;
                failedPerformers.Add(performer);
                currentResultText.text = performer.name + " fumbles the act! - Risk too high\n+0 Hype";
            }
                

            UpdateRunningTotals();

            if (i < activePerformers.Count - 1)
                yield return new WaitForSeconds(betweenPerformersDelay);
        }

        yield return new WaitForSeconds(preResultsDelay);

        MoveCardsToFinish();
        FinalizeShow();
    }

    void FinalizeShow()
    {
        cardFinishArea.GetComponent<HorizontalContainer>().ResetPerformerScales();

        int ticketMoney = attendance * player.ticketPrice;
        int profit = player.ProfitCalculator(attendance, player.ticketPrice, city.tipRate, totalHype);
        int tips = profit - ticketMoney;
        player.money += profit;

        var rentPrice = player.CalculatePerformersRent(player.performers.Values.ToList(), failedPerformers);
        var dayRent = gameManager.day < 3 ? 0 : (int)Mathf.Round(Mathf.Pow(gameManager.day/3f - 0.66f, 2) + 1);

        var totalRent = rentPrice + dayRent;

        player.money -= totalRent;

        var newReputation = player.ReputationBonusCalculator(totalHype, player.reputation) - player.reputation;
        player.reputation += newReputation;

        currentResultText.text =
            "Show complete!\n" +
            "Tickets: +" + ticketMoney + "g   Tips: +" + tips + "g\n" +
            "Performers Rent: -" + rentPrice + "g" + (dayRent > 0 ? "   Day Rent: -" + dayRent + "g" : "") + "\n" +
            "Total earned: " + (profit - totalRent <= 0 ? "" : "+") + (profit - totalRent) + "g\n" +
            "Reputation earned: +" + newReputation;
        
        gameManager.bestShow = gameManager.FindBestShow(gameManager.bestShow, new int[]{gameManager.day, totalHype, profit - totalRent});

        gameManager.UpdateUI();

        if (player.money < 0)
        {
            continueButton.colors = new ColorBlock() {normalColor = Color.darkRed};
        }

        continueButton.interactable = true;
    }

    void MoveCardsToFinish()
    {
        var toMove = new List<Transform>();

        foreach (Transform child in cardPlayedArea.transform)
        {
            child.GetComponent<PerformerCard>().performer.state = Performer.PerformerState.Null;
            child.GetComponent<PerformerCard>().cardDisplay.canBeHovered = true;
            toMove.Add(child);
        }

        foreach (var child in toMove)
            child.SetParent(cardFinishArea);
    }

    void UpdateRunningTotals()
    {
        totalHypeText.text = "Total Hype: " + totalHype;
    }
}
