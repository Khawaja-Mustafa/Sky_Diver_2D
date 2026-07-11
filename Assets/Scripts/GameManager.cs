using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Parachute Object and Variable")]
    public GameObject parachute;
    public bool isParachuteDeployed = true;
    public GameObject SmokeTrail;

    [Header("Obstacles Prefab")]
    public GameObject obstaclePrefab; // Reference to the obstacle prefab
    public GameObject spikeRingPrefab; // Reference to the spike ring prefab

    [Header("Obstacles Speed Variables")]
    public float obstacle_1_Speed; // General obstacle speed (Upwards)
    public float obstacle_2_speed; // General SpikeRing Movement speed right to left
    public float Obstacle_2_upward_speed = 0.8f;//Obstacle 2 moves towards the left, so need this to moveit upwards (Upwards)
    public float Obstacle_1_NormalSpeed = 2f;
    public float Obstacle_2_NormalSpeed = 1f;
    public float Obstacle_1_Speedup = 10f;
    public float Obstacle_2_Speedup = 4f;

    [Header("Score & Coin Speed")]
    public int coins_Collected = 0;
    public int Total_coins_Collected;
    public float Coin_Speed_upward;
    public float coin_speed_normal = 2f;
    public float coin_speedup = 10f;

    public float playerScore = 0f; // Current score
    public float bestScore = 0f; // Best score
    private bool isGameActive = false; // Track if the game is active

    [Header("GameStartPanel")]
    public GameObject GameStartPanel; // Reference to the Game Over panel
    public Text Total_Coins_Collected_Text;
    public bool IsGameStart = false;
    public Button PlayGame;
    public Button Shop_btn;
    public Button Tutorial;
    public Button Like_btn;
    public Button Setting;
    public Text Best_Score_Text; // Reference to the best score display UI text
    public Text Latest_Score_GameStartPnl;

    [Header("GameOverPanel")]
    public GameObject gameOverPanel; // Reference to the Game Over panel
    public Text coins_Collected_text; //Shows Coins Collected on gameover
    public Text Latest_Score;
    public Text Best_Score_Text_GameOver_Panel; // Reference to the best score display UI text
    public Text YourHighScore;
    public bool IsGameOver = false;
    public Button Home_btn_2;
    public Button reloadGame_btn_2;
    public Button Share_btn;
    public Button Leader_board;

    [Header("GamePlayPanel")]
    public GameObject GamePlayPanel; // Reference to the Game Over panel
    public Text Score_Text;
    public Text Coins_Collected_Text;

    [Header("GamePausePanel")]
    public GameObject gamePausePanel; // Reference to the Game Over panel
    public Button Pause_btn;
    public Button Resume_btn;
    public Button Home_btn;
    public Button Restart_btn;
    public bool IsGamePaused = false;

    [Header("GameStorePanel")]
    public GameObject gameStorePanel; // Reference to the Game Store panel
    public GameObject NotEnough_NotificationPanel;
    public Text Total_Coins_Available;
    public Button Store_btn;
    public Button Buy_btn;
    public Button Select_btn;
    public Button PlayerChange_btn_Left;
    public Button PlayerChange_btn_Right;
    public Button Close_btn;
    public Button close_notification_btn;
    public Text characterCostText;
    // Scroll Rect References
    public ScrollRect characterScrollRect; // Reference to the scroll rect
    public RectTransform characterContent; // Reference to the content of the scroll rect

    [Header("Tutorial Panel")]
    public GameObject Tutorial_Panel; // Reference to the Game Store panel
    public Button Close_tutorial;

    [System.Serializable]
    public class Character
    {
        public string name;
        public int cost;
        public GameObject characterPrefab; // Reference to the character GameObject
    }

    public List<Character> characters = new List<Character>();
    private int currentCharacterIndex = 0;

    private void Start()
    {
        //Smoke trail Scale
        SmokeTrail.transform.localScale = new Vector3(0.25f, 0.1f,0);

        // Load the total coins collected and best score from PlayerPrefs
        Total_coins_Collected = PlayerPrefs.GetInt("TotalCoinsCollected", 0);
        Total_Coins_Collected_Text.text = Total_coins_Collected.ToString();
        bestScore = PlayerPrefs.GetFloat("BestScore", 0f); // Load best score
        Best_Score_Text.text = "Best Score: " + Mathf.FloorToInt(bestScore).ToString(); // Display best score
        Best_Score_Text_GameOver_Panel.text = "Best Score: " + Mathf.FloorToInt(bestScore).ToString(); // Display best score

        // Load the last score from PlayerPrefs
        playerScore = PlayerPrefs.GetFloat("LastScore", 0f);
        Latest_Score_GameStartPnl.text = "Latest Score: " + PlayerPrefs.GetFloat("LastScore", 0f);

        GameStartPage();

        // Button listeners
        PlayGame.onClick.AddListener(GamePlay);
        Pause_btn.onClick.AddListener(GamePaused);
        Resume_btn.onClick.AddListener(GameResume);
        Home_btn.onClick.AddListener(GameStartPage);
        Home_btn_2.onClick.AddListener(GameReloadHome);
        reloadGame_btn_2.onClick.AddListener(GameReload);
        Restart_btn.onClick.AddListener(GameReload);
        Share_btn.onClick.AddListener(GameStartPage);
        Leader_board.onClick.AddListener(GameOver);
        Tutorial.onClick.AddListener(Open_tutorial_Panel);
        Close_tutorial.onClick.AddListener(close_tutorialPanel);

        // Store Panel buttons
        Store_btn.onClick.AddListener(ShowStore);
        Buy_btn.onClick.AddListener(BuyCharacter);
        Select_btn.onClick.AddListener(SelectCharacter);
        PlayerChange_btn_Left.onClick.AddListener(PreviousCharacter);
        PlayerChange_btn_Right.onClick.AddListener(NextCharacter);
        Close_btn.onClick.AddListener(CloseStore);
        close_notification_btn.onClick.AddListener(CloseNotification);

        // Initialize character display
        DisplayCurrentCharacter();
    }

    private void Update()
    {
        if (!IsGameOver && !IsGamePaused && IsGameStart)
        {
            // Check for touch input to toggle parachute deployment
            if (Input.touchCount > 0) // Check if there is at least one touch
            {
                Touch touch = Input.GetTouch(0); // Get the first touch

                // Check if the touch phase is Began (meaning the user just touched the screen)
                if (touch.phase == TouchPhase.Began)
                {
                    ToggleParachute(); // Call the method to toggle the parachute
                }
            }
        }
        if (isGameActive)
        {
            playerScore += Time.deltaTime; // Increment score based on time survived
            Score_Text.text = Mathf.FloorToInt(playerScore).ToString(); // Update score UI
        }

        // Check for game over conditions
        if (IsGameOver)
        {
            UpdateBestScore(); // Update best score when the game is over
        }
    }

    private void ToggleParachute()
    {
        isParachuteDeployed = !isParachuteDeployed;
        if (isParachuteDeployed)
        {
            parachute.SetActive(true);
            SmokeTrail.transform.localScale = new Vector3(0.25f, 0.1f, 0);
            obstacle_1_Speed = Obstacle_1_NormalSpeed;
            Obstacle_2_upward_speed = 0.15f;
            obstacle_2_speed = Obstacle_2_NormalSpeed;
            Coin_Speed_upward = coin_speed_normal;
        }
        else
        {
            parachute.SetActive(false);
            SmokeTrail.transform.localScale = new Vector3(0.25f, 0.3f, 0);
            obstacle_1_Speed = Obstacle_1_Speedup;
            Obstacle_2_upward_speed = 0.3f;
            obstacle_2_speed = Obstacle_2_Speedup;
            Coin_Speed_upward = coin_speedup;
        }
    }

    public void GameStartPage()
    {
        ClosePanels();
        // Update the Latest_Score text field with the current score
        Latest_Score_GameStartPnl.text = "Latest Score: " + Mathf.FloorToInt(playerScore).ToString();
        // Pause the game
        Time.timeScale = 0f;

        // Show the Game Start panel
        if (GameStartPanel != null)
        {
            GameStartPanel.SetActive(true);
        }
        IsGameStart = true;
        isGameActive = false; // Stop scoring when game is over
    }

    public void GamePlay()
    {
        // Reset player score
        playerScore = 0f; // Set score to zero for a new game
        PlayerPrefs.SetFloat("LastScore", 0f); // Reset last score in PlayerPrefs
        PlayerPrefs.Save(); // Ensure changes are saved
        Score_Text.text = Mathf.FloorToInt(playerScore).ToString(); // Update UI to reflect new score

        coins_Collected = 0; // Reset collected coins
        ClosePanels();
        Time.timeScale = 1f;

        if (GamePlayPanel != null)
        {
            GamePlayPanel.SetActive(true);
        }

        IsGamePaused = false;
        IsGameOver = false;
        isGameActive = true; // Start scoring when gameplay begins
        IsGameStart = true; // Ensure this is set to true

        // Activate the selected character
        ActivateSelectedCharacter();
    }


    public void GameOver()
    {
        ClosePanels();

        // Log the score for debugging
        Debug.Log("Game Over! Final Score: " + playerScore);

        // Update the Latest_Score text field with the current score
        Latest_Score.text = "Latest Score: " + Mathf.FloorToInt(playerScore).ToString();
        coins_Collected_text.text = coins_Collected.ToString();

        Total_coins_Collected += coins_Collected;
        PlayerPrefs.SetInt("TotalCoinsCollected", Total_coins_Collected);
        PlayerPrefs.Save();

        // Store the last score in PlayerPrefs
        PlayerPrefs.SetFloat("LastScore", playerScore);
        PlayerPrefs.Save();

        // Update the UI with the total coins collected
        Total_Coins_Collected_Text.text = Total_coins_Collected.ToString();

        // Pause the game
        Time.timeScale = 0f;

        // Show the Game Over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        IsGameOver = true;
        isGameActive = false; // Ensure scoring is stopped
    }


    public void GamePaused()
    {
        ClosePanels();
        // Pause the game
        Time.timeScale = 0f;
        // Show the pause panel
        if (gamePausePanel != null)
        {
            GamePlayPanel.SetActive(true);
            gamePausePanel.SetActive(true);
        }
        IsGamePaused = true;
        isGameActive = false; // Ensure scoring is inactive at pause
    }

    public void GameResume()
    {
        ClosePanels();
        // Resume the game
        Time.timeScale = 1f;
        // Show the GamePlay panel
        if (GamePlayPanel != null)
        {
            GamePlayPanel.SetActive(true);
            gamePausePanel.SetActive(false);
        }
        IsGamePaused = false;
        isGameActive = true; // Ensure scoring is continued
    }

    public void GameReload()
    {
        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameReloadHome()
    {
        SceneManager.LoadScene("New Scene");
    }

    

    private void UpdateBestScore()
    {
        // Load the best score from PlayerPrefs
        bestScore = PlayerPrefs.GetFloat("BestScore", 0f);

        // Check if current score is higher than the best score
        if (playerScore > bestScore)
        {
            bestScore = playerScore; // Update best score
            PlayerPrefs.SetFloat("BestScore", bestScore); // Save new best score
            PlayerPrefs.Save(); // Ensure changes are saved
        }

        // Update the best score UI
        Best_Score_Text.text = "Best Score: " + Mathf.FloorToInt(bestScore).ToString();
        YourHighScore.text = Mathf.FloorToInt(bestScore).ToString();
    }

    // Character Store Functionality
    private void ShowStore()
    {
        ClosePanels();
        gameStorePanel.SetActive(true);
        Total_Coins_Available.text = Total_coins_Collected.ToString();
    }

    private void DisplayCurrentCharacter()
    {
        characterCostText.text = characters[currentCharacterIndex].cost.ToString();

        // Hide all character prefabs
        foreach (var character in characters)
        {
            character.characterPrefab.SetActive(false);
        }

        // Show the currently selected character
        characters[currentCharacterIndex].characterPrefab.SetActive(true);

        // Update buttons based on ownership
        UpdateCharacterButtons();

        // Update the scroll rect position
        UpdateScrollPosition();
    }

    private void UpdateCharacterButtons()
    {
        Character currentCharacter = characters[currentCharacterIndex];
        bool isOwned = PlayerPrefs.GetInt(currentCharacter.name, 0) == 1; // Check if character is owned

        // Update the cost text and buttons based on ownership
        if (isOwned)
        {
            characterCostText.text = "Owned"; // Update cost text to "Owned"
            Buy_btn.gameObject.SetActive(false); // Hide buy button
            Select_btn.gameObject.SetActive(true); // Show select button
        }
        else
        {
            characterCostText.text = currentCharacter.cost.ToString(); // Show cost
            Buy_btn.gameObject.SetActive(true); // Show buy button
            Select_btn.gameObject.SetActive(false); // Hide select button
        }
    }


    private void UpdateScrollPosition()
    {
        // Calculate the target position based on current character index
        float targetPosition = (float)currentCharacterIndex / (characters.Count - 1);
        characterScrollRect.horizontalNormalizedPosition = targetPosition; // No need to invert for horizontal
        Debug.Log($"Current Index: {currentCharacterIndex}, Target Position: {targetPosition}, Scroll Position: {characterScrollRect.horizontalNormalizedPosition}");
    }

    private void BuyCharacter()
    {
        Character characterToBuy = characters[currentCharacterIndex];

        if (Total_coins_Collected >= characterToBuy.cost)
        {
            Total_coins_Collected -= characterToBuy.cost;
            PlayerPrefs.SetInt("TotalCoinsCollected", Total_coins_Collected);
            PlayerPrefs.Save();

            PlayerPrefs.SetInt(characterToBuy.name, 1); // Mark character as owned
            PlayerPrefs.Save();

            Total_Coins_Collected_Text.text = Total_coins_Collected.ToString(); // Update UI text
            DisplayCurrentCharacter(); // Refresh UI
        }
        else
        {
            NotEnough_NotificationPanel.SetActive(true);
            Debug.Log("Not enough coins!");
        }
    }


    private void SelectCharacter()
    {
        PlayerPrefs.SetString("SelectedCharacter", characters[currentCharacterIndex].name);
        PlayerPrefs.Save();
        Debug.Log("Selected Character: " + characters[currentCharacterIndex].name);

        // Optionally, update the UI when selecting a character
        ActivateSelectedCharacter();
    }


    private void ActivateSelectedCharacter()
    {
        string selectedCharacterName = PlayerPrefs.GetString("SelectedCharacter", characters[0].name);

        foreach (var character in characters)
        {
            character.characterPrefab.SetActive(character.name == selectedCharacterName);
        }
    }

    public void NextCharacter()
    {
        currentCharacterIndex++;
        if (currentCharacterIndex >= characters.Count)
        {
            currentCharacterIndex = 0; // Loop back to the start
        }
        DisplayCurrentCharacter();
    }

    public void PreviousCharacter()
    {
        currentCharacterIndex--;
        if (currentCharacterIndex < 0)
        {
            currentCharacterIndex = characters.Count - 1; // Loop to the end
        }
        DisplayCurrentCharacter();
    }

    public void CloseStore() 
    {
        ClosePanels();
        GameStartPanel.SetActive(true);
    }
    private void CloseNotification()
    {
        NotEnough_NotificationPanel.SetActive(false);
    }

    //Tutorial Panel
    private void Open_tutorial_Panel() 
    {
        ClosePanels();
        Tutorial_Panel.SetActive(true);
    }

    private void close_tutorialPanel()
    {
        ClosePanels();
        GameStartPanel.SetActive(true);
    }
    private void ClosePanels()
    {
        GamePlayPanel.SetActive(false);
        GameStartPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        gamePausePanel.SetActive(false);
        gameStorePanel.SetActive(false); // Close store panel when not in use
        NotEnough_NotificationPanel.SetActive(false);
        Tutorial_Panel.SetActive(false);
    }
    
}
