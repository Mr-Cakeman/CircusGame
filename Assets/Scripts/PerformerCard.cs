using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PerformerCard : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler   
{
    
    private CanvasGroup canvasGroup;

    [Header("Card Data")]

    public GameObject cardDisplayPrefab;
    public PerformerCardDisplay cardDisplay;
    public HorizontalContainer container;
    public GameObject draggedCard;
    public Performer performer = null;

    public bool isSelected = false;
    public bool canBeDragged = true;
    public bool isDragging = false;

    [Header("Sound FX")]
    [SerializeField] private AudioClip hoverSound;

    private HorizontalLayoutGroup shopLayout;
    private Vector3 pointerDownPosition;
    private float dragThreshold = 3f;

    void Start()
    {
        cardDisplay = Instantiate(cardDisplayPrefab, VisualManager.instance.transform).GetComponent<PerformerCardDisplay>();
        cardDisplay.Initialize(this);

        if (performer.state != Performer.PerformerState.Null && performer.state != Performer.PerformerState.Performing)
            shopLayout = GameManager.instance.shopContainer.GetComponent<HorizontalLayoutGroup>();

        canvasGroup = GetComponent<CanvasGroup>();

        container = transform.parent.GetComponent<HorizontalContainer>();
        draggedCard = GameObject.Find("Dragged Card");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        
        pointerDownPosition = Camera.main.WorldToScreenPoint(Input.mousePosition)/100;
        isDragging = false;

        if (GameManager.instance.selectedCard != null && GameManager.instance.selectedCard != this)
        {
            GameManager.instance.selectedCard.Deselect();
        }

        isSelected = !isSelected;
        GameManager.instance.selectedCard = isSelected ? this : null;

        if (performer.state == Performer.PerformerState.Shop)
            cardDisplay.infoTabShop.gameObject.SetActive(isSelected);
        else
            cardDisplay.infoTabShow.gameObject.SetActive(isSelected);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        
        float dragDistance = Vector3.Distance(Camera.main.WorldToScreenPoint(Input.mousePosition)/100, pointerDownPosition);
        
        if (!isDragging && dragDistance > dragThreshold & canBeDragged)
        {
            isDragging = true;
            isSelected = false;
            GameManager.instance.selectedCard = null;

            if (performer.state == Performer.PerformerState.Shop)
                cardDisplay.infoTabShop.gameObject.SetActive(isSelected);
            else
            {
                cardDisplay.infoTabShow.gameObject.SetActive(isSelected);
                RemoveCard();
            }

            canvasGroup.blocksRaycasts = false;
            cardDisplay.transform.SetAsLastSibling();
        }
        
        if (isDragging)
        {
            Vector3 mousePos = Camera.main.WorldToScreenPoint(Input.mousePosition)/100;
            transform.position = new Vector3(mousePos.x, mousePos.y, 0f);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        
        else if (!isDragging)
            return;
        
        isDragging = false;
        if (performer.state != Performer.PerformerState.Shop)
        {
            transform.position = container.transform.position;
            transform.SetParent(container.transform);
            
            GameManager.instance.backstageContainer.UpdatePerformerList();
            GameManager.instance.frontstageContainer.UpdatePerformerList();
        }
        
        else if (performer.state == Performer.PerformerState.Shop)
        {
            shopLayout.spacing = 0.1f;
            shopLayout.spacing = 0;
        }
        
        canvasGroup.blocksRaycasts = true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null && !isSelected)
        {
            cardDisplay.isHovered = true;
            if (performer.state == Performer.PerformerState.Shop)            
            {
                cardDisplay.infoTabShop.gameObject.SetActive(true);
            }
            else
            {
                cardDisplay.infoTabShow.gameObject.SetActive(true);
            }  
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null && !isSelected)
        {
            if (performer.state == Performer.PerformerState.Shop)            
            {
                cardDisplay.infoTabShop.gameObject.SetActive(false);
            }
            else
            {
                cardDisplay.infoTabShow.gameObject.SetActive(false);
            }
        }
        cardDisplay.isHovered = false;
    }
    public void Deselect()
    {
        isSelected = false;
        if (performer.state == Performer.PerformerState.Shop)
            cardDisplay.infoTabShop.gameObject.SetActive(false);
        else
            cardDisplay.infoTabShow.gameObject.SetActive(false);
    }

    public void RemoveCard()
    {
        container.performers.Remove(this);
        transform.SetParent(draggedCard.transform, true);
    }

    void OnDestroy()
    {
        // print("successful destruction.");
        // print("The Destroyed object is: " + performer.name + " " + transform.parent);

        if (cardDisplay != null)
        {
            Destroy(cardDisplay.gameObject);
        }

        if (performer != null)
            Destroy(performer);
    }
}
