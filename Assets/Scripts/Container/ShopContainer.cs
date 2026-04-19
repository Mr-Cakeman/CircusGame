using System.Collections.Generic;
using UnityEngine;

public class ShopContainer : MonoBehaviour
{

    public enum SlotType { Performers, Upgrades}
    public SlotType slotType;
    public List<Performer> shopPerformers;
    public GameObject performerCardPrefab;
    public int shopSlots;

    static Performer[] allPerformers;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        allPerformers = Resources.LoadAll<Performer>("Performers");
        if (slotType != SlotType.Performers)
            return;
        
        if (allPerformers == null || allPerformers.Length == 0)
            Debug.LogError("ShopContainer: No Performers found in Resources/Performers/");

        shopPerformers = CreateShopList(shopSlots);
        FillShop();
    }


    public List<Performer> CreateShopList(int count)
    {
        if (slotType != SlotType.Performers)
        {
            print("retard prøvede at shoppe i en ting som ikke er en shop");
            return new List<Performer>();
        }

        if (allPerformers == null || allPerformers.Length == 0)
            return new List<Performer>();

        List<Performer> pool = new List<Performer>(allPerformers);
        List<Performer> selection = new List<Performer>();

        count = Mathf.Min(count, pool.Count);
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, pool.Count);
            selection.Add(pool[randomIndex]);
            pool.RemoveAt(randomIndex);
        }

        return selection;
    }

    public void FillShop()
    {
        foreach (var performerEntry in shopPerformers)
        {
            var cardObj = Instantiate(performerCardPrefab, transform.position, Quaternion.identity);
            cardObj.SetActive(false);

            Performer newPerformer = performerEntry.CreatePerformer();
            newPerformer.state = Performer.PerformerState.Shop;

            cardObj.GetComponent<PerformerCard>().performer = newPerformer;
            cardObj.transform.SetParent(transform);
            cardObj.transform.localScale = Vector3.one;
            
            cardObj.SetActive(true);
        }
    }

    public void DeleteCards()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
