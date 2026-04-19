using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        ShowSetup,
        Shopping,
        ShowPlaying,
        CityView,
        GameOver
    }

    public static GameManager instance;
    public GameState CurrentState { get; private set; }
    

    [Header("Stats")]
    public Player player;
    public City currentCity;
    public int roundRisk = 30;
    public int day = 0;
    public int[] bestShow = {0, 0, 0}; // show dag, hype og money

    [Header("Displays")]
    public TextMeshProUGUI playerInfoDisplay;
    public TextMeshProUGUI playerInfoShadow;

    [Header("UI's")]
    public GameObject circusSetupUI;
    public GameObject shopUI;
    public GameObject circusPlayUI;
    public GameObject cityViewUI;
    public GameObject gameOverUI;
    public Button startShowButton;
    public GameObject backstageText;
    public HypeRiskDisplay hypeRiskDisplay;

    public ShowPlayingManager showPlayingManager;
    public PerformerCard selectedCard;

    [Header("Containers")]
    public HorizontalContainer backstageContainer;
    public HorizontalContainer frontstageContainer;
    public ShopContainer shopContainer;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentCity = ScriptableObject.CreateInstance<City>();
        currentCity.GenerateCity();
        currentCity.citySize = Random.Range(1, 3);
        print("The City " + currentCity.name + " is of size " + currentCity.citySize + " with the tip rate of " + currentCity.tipRate +
        "\nPreferred performer type: " + currentCity.preferredType + "  -  Disliked performer type: " + currentCity.dislikedType);

        ToggleBackstageDisplay(false);
        GoToShopping();
        cityViewUI.SetActive(true);

        shopContainer.DeleteCards();
        shopContainer.shopPerformers.Clear();
        shopContainer.shopPerformers = shopContainer.CreateShopList(shopContainer.shopSlots);
        shopContainer.FillShop();
        
        GoToCityView();
    }

    void Update()
    {
        hypeRiskDisplay.UpdateValues(this);
    }

    public void UpdateUI()
    {
        playerInfoDisplay.text = "Day: " + day +
        "\nGold: " + player.money + "g" +
        "\nReputation: " + player.reputation;

        playerInfoShadow.text = playerInfoDisplay.text;

        cityViewUI.GetComponent<CityView>().UpdateCityHUD(this);

        if (frontstageContainer.performers.Count > 0)
            startShowButton.interactable = true;
        
        else
            startShowButton.interactable = false;;
    }

    public void ToggleBackstageDisplay(bool toggle)
    {
        backstageContainer.gameObject.SetActive(toggle);
        backstageText.SetActive(toggle);
    }

    public int[] FindBestShow(int[] oldBestShow, int[] newShow)
    {
        if (newShow[2] >= oldBestShow[2]) return newShow;
        else if (newShow[1] >= oldBestShow[1]) return newShow;

        return oldBestShow;
    }

    public int FindRoundRisk(City city)
    {
        float cityBasedScale = (float)(1 - city.citySize * 0.1);
        int randomRisk = Random.Range(30, 45);

        return (int)(randomRisk * cityBasedScale);
    }

    public void BeginNewDay()
    {
        if (player.money < 0)
        {
            EndGame();
            return;
        }

        day++;
        currentCity.GenerateCity();

        StartCoroutine(DaySetup());
    }

    public IEnumerator DaySetup()
    {
        GoToShopping();
        cityViewUI.SetActive(true);

        shopContainer.DeleteCards();
        shopContainer.shopPerformers.Clear();
        shopContainer.shopPerformers = shopContainer.CreateShopList(shopContainer.shopSlots);
        shopContainer.FillShop();

        yield return new WaitForSeconds(0.05f);
        
        GoToCityView();
    }

     public void OnContinueClicked()
    {
        if (player.money < 0) EndGame();

        else GoToCityView();
    }

    void TransitionTo(GameState newState)
    {
        ExitState(CurrentState);
        if (selectedCard) selectedCard.Deselect();
        selectedCard = null;
        CurrentState = newState;
        EnterState(CurrentState);
    }

    void EnterState(GameState state)
    {
        UpdateUI();
        if (state != GameState.ShowPlaying)
            frontstageContainer.MovePerformers(frontstageContainer.performers, backstageContainer);
        
        switch (state)
        {
            case GameState.ShowSetup:
                ToggleBackstageDisplay(true);

                roundRisk = FindRoundRisk(currentCity);
                shopUI.SetActive(false);
                circusPlayUI.SetActive(false);
                cityViewUI.SetActive(false);

                circusSetupUI.SetActive(true);
                break;

            case GameState.ShowPlaying:
                SoundManager.instance.SwitchToShow();
                ToggleBackstageDisplay(false);

                circusSetupUI.SetActive(false);
                shopUI.SetActive(false);
                cityViewUI.SetActive(false);

                circusPlayUI.SetActive(true);
                showPlayingManager.InitializeShow(player, this, currentCity);
                break;

            case GameState.Shopping:
                ToggleBackstageDisplay(true);

                circusSetupUI.SetActive(false);
                circusPlayUI.SetActive(false);
                cityViewUI.SetActive(false);

                shopUI.SetActive(true);
                break;
            
            case GameState.CityView:
                ToggleBackstageDisplay(false);

                circusSetupUI.SetActive(false);
                circusPlayUI.SetActive(false);
                shopUI.SetActive(false);

                cityViewUI.SetActive(true);
                break;
            
            case GameState.GameOver:
                ToggleBackstageDisplay(false);

                circusSetupUI.SetActive(false);
                circusPlayUI.SetActive(false);
                shopUI.SetActive(false);
                shopContainer.shopPerformers.Clear();
                shopContainer.DeleteCards();

                SoundManager.instance.GameEnd();
                gameOverUI.GetComponent<LoseScreen>().SetStats(day, bestShow);
                gameOverUI.SetActive(true);
                break;
        }
    }

    void ExitState(GameState state)
    {
        switch (state)
        {
            case GameState.ShowSetup:
                break;

            case GameState.ShowPlaying:    
                SoundManager.instance.SwitchToMain();         
                break;

            case GameState.Shopping:
                break;
            
            case GameState.CityView:
                break;
            
            case GameState.GameOver:
                break;
        }
    }

    public void StartShow()
    {
        TransitionTo(GameState.ShowPlaying);
    }

    public void GoToShopping()
    {
        TransitionTo(GameState.Shopping);
    }

    public void GoToShowSetup()
    {
        TransitionTo(GameState.ShowSetup);
    }

    public void GoToCityView()
    {
        TransitionTo(GameState.CityView);
    }
    
    public void EndGame()
    {
        TransitionTo(GameState.GameOver);
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        print("Game Closed.");
        Application.Quit();
    }
}

