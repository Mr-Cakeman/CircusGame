using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Player : MonoBehaviour
{
    public Dictionary<int, Performer> performers = new Dictionary<int, Performer>();
    public List<Performer> selectPerformers = new List<Performer>();
    
    [Header("Player Stats")]
    public int reputation = 10;
    public int ticketPrice = 1;
    public int money = 100;
    

    void Awake()
    {
        foreach (var performer in selectPerformers)
        {
            var newPerformer = performer.CreatePerformer();
            newPerformer.index = performers.Count;
            newPerformer.state = Performer.PerformerState.InBackstage;
            performers[performers.Count] = newPerformer;
        }
    }

    public void SortPerformers()
    {
        var sortedPerformers = new Dictionary<int, Performer>();
        var index = 0;

        foreach (var performerEntry in performers.OrderBy(p => p.Value.index))
        {
            sortedPerformers[index] = performerEntry.Value;
            performerEntry.Value.index = index;
            index++;
        }

        performers = sortedPerformers;
    }

    public int AttendanceCalculator(City city)
    {
        return (int)((0.5f + (0.07f * city.citySize)) * Mathf.Sqrt(reputation) * Random.Range(0.85f, 1.15f));
    }

    public int ArtistHypeRiskCalculator(Performer performer, int roundRisk, List<Performer> completePerformers, float modifier = 1f)
    {
        float performanceModifier = 1f * modifier;
        var totalRisk = performer.riskLevel;

        foreach (var performerEntry in completePerformers)
        {
            totalRisk += performerEntry.riskLevel;
        }

        if (roundRisk < totalRisk)
        {
            var riskPct = (float)roundRisk / totalRisk;
            var randomValue = Random.Range(0f, 1f);
            if (riskPct < randomValue)
            {
                performanceModifier = 0f;
            }
            else
            {
                print("Close one!");
            }

        }    
    
        var hypeGenerated = (int)(performer.hypeLevel * performanceModifier); // * Udstyr bonus skal tilføjes
        return hypeGenerated;
    }

    public int ProfitCalculator(int attendance, int ticketPrice, float tipRate, int hypeGenerated)
    {
        var ticketMoney = attendance * ticketPrice;

        // Tip Rate kommer fra byen, få checket allat ivan
        // Det er done bubba - Ivan fra fremtiden
        var tips = (int)(attendance * tipRate * (hypeGenerated > 0 ? Mathf.Sqrt(hypeGenerated) : 0));

        var totalProfit = ticketMoney + tips;

        return totalProfit;
    }

    public int CalculatePerformersRent(List<Performer> performers, List<Performer> failedPerformers)
    {
        var rentPrice = 0;
        foreach (var performer in performers)
        {
            if (failedPerformers.Contains(performer))
                rentPrice += performer.rentPrice * 2;
            else
                rentPrice += performer.rentPrice;
        }    
        
        return rentPrice;
    }

    public int ReputationBonusCalculator(int hype, float reputation)
    {
        var reputationBonus = hype/reputation;
        var newReputation = reputation + reputationBonus;

        return (int)newReputation;
    }

    public int BuyObject(GameObject boughtObject)
    {
        if (boughtObject.GetComponent<PerformerCard>() != null)
        {           
            var card = boughtObject.GetComponent<PerformerCard>();
            if (money - card.performer.price >= 0)
            {
                card.performer.index = performers.Count;
                performers.Add(performers.Count, card.performer);
                return card.performer.price;
            }
            return -1;
        }

        return -1;
    }

}