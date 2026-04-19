using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HorizontalContainer : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    public List<PerformerCard> performers;
    public GameObject draggedCard;
    
    public int maxCards;
    public enum SlotType {Backstage, Frontstage, Sell}
    public SlotType slotType;

    public HoverComponent hoverCard;

    private Player player;
    

   void Awake()
    {
        player = FindAnyObjectByType<Player>();
        GetComponent<BoxCollider2D>().size = GetComponent<RectTransform>().sizeDelta;
    }
        

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform performer in transform)
        {
            performers.Add(performer.GetComponent<PerformerCard>());
            performer.GetComponent<PerformerCard>().container = this;
            performer.GetComponent<PerformerCard>().draggedCard = draggedCard;
        }
    }


    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null || performers.Count >= maxCards)
            return;

        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        var performerEntry = eventData.pointerDrag.GetComponent<PerformerCard>();
        
        if (performerEntry.container != this 
        && !performerEntry.performer.state.Equals(Performer.PerformerState.Shop) 
        && !performerEntry.performer.state.Equals(Performer.PerformerState.Null))
        {
            performerEntry.transform.SetParent(transform);
            performers.Add(performerEntry);

            performerEntry.container = this;
            if (slotType == SlotType.Frontstage)
            {
                performerEntry.performer.state = Performer.PerformerState.Active;
            }

            else if (slotType == SlotType.Backstage)
            {
                performerEntry.performer.state = Performer.PerformerState.InBackstage;
            }

            else if (slotType == SlotType.Sell)
            {
                hoverCard.gameObject.SetActive(false);
                player.performers.Remove(performerEntry.performer.index);
                player.money += performerEntry.performer.price/2;
                performers.Remove(performerEntry);
                GameManager.instance.selectedCard = null;

                player.SortPerformers();
                GameManager.instance.UpdateUI();
                Destroy(performerEntry.gameObject);
            }
        }

        else if (performerEntry.performer.state == Performer.PerformerState.Shop)
        {
            hoverCard.gameObject.SetActive(false);
            var playerBuy = player.BuyObject(performerEntry.gameObject);

            if (playerBuy == -1)
                return;
            
            player.money -= playerBuy;

            performerEntry.performer.state = Performer.PerformerState.InBackstage;
            performerEntry.transform.SetParent(transform);
            performers.Add(performerEntry);

            performerEntry.container = this;

            performerEntry.cardDisplay.infoTabShop.gameObject.SetActive(false);
            performerEntry.cardDisplay.priceTag.SetActive(false);

        }

        GameManager.instance.backstageContainer.UpdatePerformerList();
        GameManager.instance.frontstageContainer.UpdatePerformerList();

        GameManager.instance.UpdateUI();
    }

    public void MovePerformers(List<PerformerCard> performerCards, HorizontalContainer targetContainer)
    {
        var cardsToMove = new List<PerformerCard>(performerCards);
        foreach (var performerCard in cardsToMove)
        {
            performerCard.transform.SetParent(targetContainer.transform);
            performers.Remove(performerCard);
            targetContainer.performers.Add(performerCard);
            performerCard.container = targetContainer;

            if (slotType == SlotType.Frontstage)
            {
                performerCard.performer.state = Performer.PerformerState.InBackstage;
            }
            else
            {
                performerCard.performer.state = Performer.PerformerState.Active;
            }
            GameManager.instance.UpdateUI();
        }
    }

    public void UpdatePerformerList()
    {
        var newPerformers = new List<PerformerCard>();

        foreach (Transform child in transform)
        {
            newPerformers.Add(child.GetComponent<PerformerCard>());
        }

        performers = newPerformers;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        var card = eventData.pointerDrag.GetComponent<PerformerCard>();

        if (card.performer.state == Performer.PerformerState.Shop && slotType == SlotType.Backstage && player.money - card.performer.price >= 0 && performers.Count < maxCards)
        {
            hoverCard.gameObject.SetActive(true);
            hoverCard.text.text = "Buy Card for " + card.performer.price + "g";
        }

        else if (card.performer.state == Performer.PerformerState.InBackstage && slotType == SlotType.Sell)
        {
            hoverCard.gameObject.SetActive(true);
            hoverCard.text.text = "Sell for " + card.performer.price/2 + "g";
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (slotType == SlotType.Frontstage) return;

        else if (eventData.pointerDrag == null) return;

        hoverCard.gameObject.SetActive(false);
    }

    public void ScalePerformers()
    {
        foreach (Transform child in transform)
        {
            var card = child.GetComponent<PerformerCard>();
            var color = 1 + (0.2f * (1 + child.GetSiblingIndex() - transform.childCount));
            card.cardDisplay.cardImage.color = new Color(color, color, color);
            card.transform.localScale = Vector3.one * (1.2f + (0.1f * (1 + child.GetSiblingIndex() - transform.childCount)));
        }
    }

    public void ResetPerformerScales()
    {
        foreach (Transform child in transform)
        {
            var card = child.GetComponent<PerformerCard>();
            card.cardDisplay.cardImage.color = Color.white;
            card.transform.localScale = Vector3.one;
        }
    }


}
