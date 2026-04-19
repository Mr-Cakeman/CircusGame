using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using System.Collections;

public class PerformerCardInfoTab : MonoBehaviour
{
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardType;
    public Image cardTypeBackground;

    public TextMeshProUGUI cardDescription;
    public TextMeshProUGUI riskLevel;
    public TextMeshProUGUI hypeLevel;
    public TextMeshProUGUI moraleLevel;

    public void Initialize()
    {
        cardName = transform.Find("Name").GetComponent<TextMeshProUGUI>();
        cardType = transform.Find("Type").GetComponent<TextMeshProUGUI>();
        cardTypeBackground = transform.Find("Type Background").GetComponent<Image>();
        
        riskLevel = transform.Find("Risk Level").GetComponent<TextMeshProUGUI>();
        hypeLevel = transform.Find("Hype Level").GetComponent<TextMeshProUGUI>();
  
        if (gameObject.name == "Info Tab Shop")
        {
            cardDescription = transform.Find("Description").GetComponent<TextMeshProUGUI>();
        }
        else
        {
            moraleLevel = transform.Find("Morale Level").GetComponent<TextMeshProUGUI>();

        }
    }

    public void SetTypeColor(Performer.Type type)
    {
        switch (type)
        {
            case Performer.Type.Acrobat:
                cardTypeBackground.color = new Color32(189, 104, 5, 255);
                cardType.color = new Color32(255, 223, 128, 255);
                break;
            
            case Performer.Type.Animal_Handler:   
                cardTypeBackground.color = new Color32(71, 92, 20, 255);
                cardType.color = new Color32(154, 189, 68, 255);
                break;
            
            case Performer.Type.Daredevil:
                cardTypeBackground.color = new Color32(156, 17, 24, 255);
                cardType.color = new Color32(255, 143, 102, 255);
                break;
            
            case Performer.Type.Entertainer:
                cardTypeBackground.color = new Color32(45, 64, 185, 255);
                cardType.color = new Color32(98, 164, 240, 255);
                break;
        }
    }

}

public class PerformerCardDisplay : MonoBehaviour
{
    public PerformerCard parentCard;
    public Performer performer = null;
    public GameObject rotationPivot;
    public bool isHovered = false;
    public bool canBeHovered = true;

    Transform infoTabShowObject;
    Transform infoTabShopObject;

    public PerformerCardInfoTab infoTabShow;
    public PerformerCardInfoTab infoTabShop;

    private bool initialize = false;
    public Image cardImage;
    private Transform shadow;
    private bool performing = false;
    private RectTransform rectTransform;
    private Material mat;
    
    public GameObject priceTag;
    public TextMeshProUGUI price;

    [Header("Sound FX")]
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip failSound;

    [Header("Particles")]
    [SerializeField] ParticleSystem starParticles;
    [SerializeField] ParticleSystem stunParticles;

    [SerializeField] GameObject preferredType;
    [SerializeField] GameObject dislikedType;

    Vector3 movementDelta;
    Vector3 rotationDelta;


    public void Initialize(PerformerCard target)
    {
        parentCard = target;
        performer = target.performer;
        canBeHovered = true;

        var instancedMat = new Material(cardImage.material);
        cardImage.material = instancedMat;
        mat = instancedMat;

        initialize = true;
    }

    void Awake()
    {
        cardImage = transform.Find("Rotation Pivot/Image").GetComponent<Image>();
        shadow = transform.Find("Rotation Pivot/Shadow");
        rectTransform = GetComponent<RectTransform>();
        
        infoTabShowObject = transform.Find("Info Tab Show");
        infoTabShopObject = transform.Find("Info Tab Shop");

        infoTabShopObject.AddComponent<PerformerCardInfoTab>();
        infoTabShowObject.AddComponent<PerformerCardInfoTab>();

        infoTabShow = infoTabShowObject.GetComponent<PerformerCardInfoTab>();
        infoTabShop = infoTabShopObject.GetComponent<PerformerCardInfoTab>();

        infoTabShow.Initialize();
        infoTabShop.Initialize();
    }
    
    void Start()
    {
        if (performer != null)
        {
            cardImage.sprite = performer.icon;

            string performerType;

            if (performer.type == Performer.Type.Animal_Handler) performerType = "Animal Handler";
            else performerType = performer.type.ToString().ToUpper();

            infoTabShop.cardName.text = performer.name.ToUpper();
            infoTabShop.cardType.text = performerType;
            infoTabShop.cardDescription.text = performer.description;
            infoTabShop.riskLevel.text = "Risk: " + performer.riskLevel.ToString();
            infoTabShop.hypeLevel.text = "Hype: " + performer.hypeLevel.ToString();
            price.text = "Price: " + performer.price.ToString() + "g" + 
            "\nRent: " + performer.rentPrice.ToString() + "g";

            if (performer.state == Performer.PerformerState.Shop)
                priceTag.SetActive(true);

            infoTabShow.cardName.text = performer.name.ToUpper();
            infoTabShow.cardType.text = performerType;
            infoTabShow.riskLevel.text = "Risk: " + performer.riskLevel.ToString();
            infoTabShow.hypeLevel.text = "Hype: " + performer.hypeLevel.ToString();
            infoTabShow.moraleLevel.text = "Rent: " + performer.rentPrice.ToString() + "g"; // TILBAGE TIL MORALE SENERE

            infoTabShow.SetTypeColor(performer.type);
            infoTabShop.SetTypeColor(performer.type);
            //infoTabShop.cardTypeBackground.color = Color.red;
            
            mat.SetTexture("_CardTex", performer.icon.texture);
        }
    }

    void Update()
    {
        if (initialize && rotationPivot.activeSelf)
        {
            FollowMovement();

            if (GameManager.instance.currentCity.preferredType == performer.type)
            {
                preferredType.SetActive(true);
                dislikedType.SetActive(false);
            }

            else if (GameManager.instance.currentCity.dislikedType == performer.type)
            {
                preferredType.SetActive(false);
                dislikedType.SetActive(true);
            }

            else
            {
                preferredType.SetActive(false);
                dislikedType.SetActive(false);
            }

            if (performer.state != Performer.PerformerState.Shop)
            {
                infoTabShow.riskLevel.text = "Risk: " + performer.riskLevel.ToString();
                infoTabShow.hypeLevel.text = "Hype: " + performer.hypeLevel.ToString();
                infoTabShow.moraleLevel.text = "Rent: " + performer.rentPrice.ToString() + "g"; // TILBAGE TIL MORALE SENERE
            }

            if (performer.state == Performer.PerformerState.Performing)
            {
                if (performing)
                    return;
                
                rotationPivot.transform.localPosition = Vector3.Lerp(rotationPivot.transform.localPosition, Vector3.zero, 10f * Time.deltaTime);
                rotationPivot.transform.localRotation = Quaternion.Lerp(rotationPivot.transform.localRotation, Quaternion.identity, 2f * Time.deltaTime);
            }

            else
            {
                if (isHovered && canBeHovered)
                {
                    MouseTilt();
                    transform.SetAsLastSibling();
                    rotationPivot.transform.localScale = Vector3.Lerp(rotationPivot.transform.localScale, Vector3.one * 1.05f, 30f * Time.deltaTime);
                }
                else
                {
                    rotationPivot.transform.rotation = Quaternion.Lerp(rotationPivot.transform.rotation, Quaternion.Euler(0, 0, rotationPivot.transform.rotation.z), 10f * Time.deltaTime);
                }

                if (parentCard.isSelected)
                {
                    transform.SetAsLastSibling();
                    var offset = new Vector3(0f, 20f, isHovered ? GetTiltForwardOffset() : 0f);
                    rotationPivot.transform.localPosition = Vector3.Lerp(rotationPivot.transform.localPosition, offset, 20f * Time.deltaTime);

                    infoTabShop.transform.localScale = Vector3.Lerp(infoTabShop.transform.localScale, Vector3.one * 1.5f, 20f * Time.deltaTime);
                    infoTabShow.transform.localScale = Vector3.Lerp(infoTabShow.transform.localScale, Vector3.one * 1.5f, 20f * Time.deltaTime);
                }
                else
                {
                    var target = new Vector3(0f, 0f, isHovered ? GetTiltForwardOffset() : 0f);
                    rotationPivot.transform.localPosition = Vector3.Lerp(rotationPivot.transform.localPosition, target, 20f * Time.deltaTime);

                    infoTabShop.transform.localScale = Vector3.Lerp(infoTabShop.transform.localScale, Vector3.one * 1.3f, 20f * Time.deltaTime);
                    infoTabShow.transform.localScale = Vector3.Lerp(infoTabShow.transform.localScale, Vector3.one * 1.3f, 20f * Time.deltaTime);
                }

                if (parentCard.isDragging)
                {
                    rotationPivot.transform.localScale = Vector3.Lerp(rotationPivot.transform.localScale, Vector3.one * 1.1f, 30f * Time.deltaTime);
                    FollowRotation();
                }

                else
                {
                    rotationPivot.transform.localScale = Vector3.Lerp(rotationPivot.transform.localScale, Vector3.one, 30f * Time.deltaTime);
                }
            }

            mat.SetVector("_Rotation", new Vector2(rotationPivot.transform.rotation.y * -5f, rotationPivot.transform.rotation.x * 5f));
            transform.localScale = Vector3.Lerp(transform.localScale, parentCard.transform.localScale, 20 * Time.deltaTime);
        }
        
        rotationPivot.SetActive(parentCard.gameObject.activeInHierarchy);
    }

    public void Perform(bool isSuccess, int streak, int cityModifier)
    {
        performing = true;

        if (!isSuccess)
        {
            SoundManager.instance.PlaySoundClip(failSound, transform, 0.3f, 1f);
            StartCoroutine(ShakeCard(10f, 50f, 0.2f));
            stunParticles.Play();
            return;
        }

        if (cityModifier == 1)
        {
            var pitch = 2f;
            SoundManager.instance.PlaySoundClip(successSound, transform, 0.3f, pitch);
            StartCoroutine(TurnCard(20f, 0.5f));
            StartCoroutine(JumpCard(100f, 0.3f, 0.3f));
            starParticles.Play();
            return;
        }
        else if (cityModifier == -1)
        {
            var pitch = 0.7f;
            SoundManager.instance.PlaySoundClip(successSound, transform, 0.3f, pitch);
            StartCoroutine(TurnCard(10f, 0.5f));
            StartCoroutine(JumpCard(30f, 0.3f, 0.3f));
            stunParticles.Play();
            starParticles.Play();
            return;
        }

        else
        {
            var pitch = 1f + (0.1f * streak);
            SoundManager.instance.PlaySoundClip(successSound, transform, 0.3f, pitch);
            StartCoroutine(TurnCard(15f, 0.5f));
            StartCoroutine(JumpCard(50f, 0.3f, 0.3f));
            starParticles.Play();
        }
        return;
    }

    private IEnumerator TurnCard(float magnitude, float duration)
    {
        float elapsed = 0f;
        float rotationZ = Random.Range(-1f, 1f) * magnitude * 0.5f;

        while (elapsed < duration)
        {
            rotationPivot.transform.rotation = Quaternion.Lerp(rotationPivot.transform.rotation, Quaternion.Euler(0, 0, rotationZ), 5f * Time.deltaTime);

            elapsed += Time.deltaTime;
            yield return null;
        }

        performing = false;
    }

    private IEnumerator ShakeCard(float magnitude, float shakeSpeed, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            var rotationZ = Mathf.Sin(elapsed * shakeSpeed) * magnitude;
            rotationPivot.transform.rotation = Quaternion.Lerp(rotationPivot.transform.rotation, Quaternion.Euler(0, 0, rotationZ), 20f * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        performing = false;
    }

    private IEnumerator JumpCard(float height, float duration, float fall)
    {
        Vector3 originalPos = rotationPivot.transform.localPosition;
        Vector3 targetPos = originalPos + new Vector3(0, height, 0);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            var normalizedProgress = elapsed / duration;
            var easeValue = EaseOutQuad(normalizedProgress);

            rotationPivot.transform.localPosition = Vector3.Lerp(originalPos, targetPos, easeValue);
            elapsed += Time.deltaTime;
            yield return null;
        }
        while (elapsed < duration + fall)
        {
            var normalizedProgress = (elapsed - duration) / fall;
            var easeValue = 1 - EaseInQuad(normalizedProgress);

            rotationPivot.transform.localPosition = Vector3.Lerp(originalPos, targetPos, easeValue);
            elapsed += Time.deltaTime;
            yield return null;
        }
        performing = false;
    }

    private float EaseInQuad(float x)
    {
        return x * x;
    }    
    private float EaseOutQuad(float x)
    {
        return 1 - (1 - x) * (1 - x);
    }

    private void FollowMovement()
    {        
        transform.position = Vector3.Lerp(transform.position, parentCard.transform.position, 20f * Time.deltaTime);
        Vector3 offset = transform.position + new Vector3(1.88f, -1.2f) - Vector3.up * (parentCard.isDragging ? 5f : 0);
        shadow.transform.position = Vector3.Lerp(shadow.transform.position, offset, 20f * Time.deltaTime);
    }

    private void FollowRotation()
    {
        Vector3 movement = rotationPivot.transform.position - parentCard.transform.position;
        movementDelta = Vector3.Lerp(movementDelta, movement, 20 * Time.deltaTime);
        Vector3 movementRotation = movement * 5;
        rotationDelta = Vector3.Lerp(rotationDelta, movementRotation, 10 * Time.deltaTime);
        rotationPivot.transform.eulerAngles = new Vector3(rotationPivot.transform.eulerAngles.x, rotationPivot.transform.eulerAngles.y, Mathf.Clamp(rotationDelta.x, -60, 60));
    }

    private void MouseTilt()
    {
        Vector3 tiltInput = Camera.main.WorldToScreenPoint(Input.mousePosition)/100 - parentCard.transform.position;

        float magnitude = 0.5f;
        float rotationX = tiltInput.y * magnitude;
        float rotationY = tiltInput.x * -magnitude;

        // Debug.DrawRay(parentCard.transform.position, tiltInput * 100f, Color.red);

        rotationPivot.transform.rotation = Quaternion.Lerp(rotationPivot.transform.rotation, Quaternion.Euler(rotationX, rotationY, 0), 10f * Time.deltaTime);
    }

    private float GetTiltForwardOffset()
    {
        Vector3 euler = rotationPivot.transform.localEulerAngles;
        float tiltX = Mathf.DeltaAngle(0f, euler.x);
        float tiltY = Mathf.DeltaAngle(0f, euler.y);

        Vector2 cardSize = rectTransform.rect.size;
        float halfDiag = cardSize.magnitude * 0.5f;

        float sinX = Mathf.Abs(Mathf.Sin(tiltX * Mathf.Deg2Rad));
        float sinY = Mathf.Abs(Mathf.Sin(tiltY * Mathf.Deg2Rad));

        return -halfDiag * Mathf.Max(sinX, sinY);
    }

    void OnDestroy()
    {
        if (mat != null)
            Destroy(mat);
    }
}
