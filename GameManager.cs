using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    void Awake()
    {
        //Ensure only one GameManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [SerializeField] private GameState currentState = GameState.Menu;
    public GameState CurrentState => currentState;

    [Header("Feature Toggles")]
    public bool useTimerSystem = false;
    public bool useCheckpointSystem = false;

    [Header("Timer Settings")]
    public float gameTimeLimit = 30f;
    public float maxTimeLimit = 60f;


    [Header("Current Timer Status")]
    [SerializeField] private float timeRemaining;

    public float TimeRemaining => timeRemaining;
    public bool IsTimeUp => timeRemaining <= 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        timeRemaining = gameTimeLimit;

        //Subscribe to scene loading events
        SceneManager.sceneLoaded += OnSceneLoaded;

        //Set initial state based on current scene
        CheckAndSetStateBasedOnScene();

        Debug.Log($"GameManager started! Timer: {timeRemaining}s, State: {currentState}");
    }

    void OnDestroy()
    {
        //Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    //This gets called every time a new scene loads
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene loaded: {scene.name}");
        CheckAndSetStateBasedOnScene();
    }

    //Centralized method to set state based on current scene
    private void CheckAndSetStateBasedOnScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        string sceneName = currentScene.name;

        if (sceneName == "MainMenu")
        {
            currentState = GameState.Menu;
            Debug.Log("Set state to Menu (Main Menu scene)");
        }
        else
        {
            //Any non-menu scene should be Playing
            currentState = GameState.Playing;
            Time.timeScale = 1f; // Make sure time is running
            Debug.Log($"Set state to Playing (Game scene: {sceneName})");
        }
    }



    // Update is called once per frame
    void Update()
    {
        if (useTimerSystem == true &&  currentState == GameState.Playing)
        {
            timeRemaining -= Time.deltaTime;

            //Check if time ran out 
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                GameOver("Time Up");
            }
        }
        

        //// Debug: Press T to see current time
        //if (Input.GetKeyDown(KeyCode.T))
        //{
        //    Debug.Log($"Time remaining: {timeRemaining:F1}s, State: {currentState}");
        //}

        //// Debug: Press G to trigger game over manually
        //if (Input.GetKeyDown(KeyCode.G))
        //{
        //    GameOver("Debug Test");
        //}

        //if (Input.GetKeyDown(KeyCode.R))
        //{
        //    RestartGame();
        //}

        // Debug: Press P to toggle pause
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
        
    }

    public enum GameState
    {
        Menu, Start, Playing, Paused, GameOver
    }

    public void GameOver(string reason)
    {
        // Don't trigger game over multiple times
        if (currentState == GameState.GameOver) return;

        Debug.Log($"GAME OVER! Reason: {reason}");
        Debug.Log($"Final Stats - Time: {timeRemaining:F1}s remaining");

        // Change state (this stops timer countdown automatically)
        currentState = GameState.GameOver;

        // Stop time to freeze all movement and animations
        Time.timeScale = 0f;

        // TODO: Show game over UI 
        Debug.Log("Game Over UI would show here");
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Supernova...");
        //Reset core game state
        currentState = GameState.Playing;
        //Reset timer system  
        timeRemaining = gameTimeLimit;
        //Unfreeze time 
        Time.timeScale = 1f;

        // HYBRID: Reset fuel via direct communication (for restart only)
        //originally tried using find object by type but its been depreciated double check this if issues arise 
        // FindFirstObjectByType<FuelGauge>().ResetFuel();
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log($"Game restarted! Timer: {timeRemaining}s, State: {currentState}");

        
    }

    public void TogglePause()
    {
        // Can't pause during game over (prevents conflicts)
        if (currentState == GameState.GameOver)
        {
            Debug.Log("Cannot pause - game is over. Press R to restart.");
            return;
        }

        // Toggle between Playing and Paused
        if (currentState == GameState.Playing)
        {
            // PAUSE the game
            currentState = GameState.Paused;
            Time.timeScale = 0f;  // Freeze everything gameplay-wise
            Debug.Log("Game PAUSED");
        }
        else if (currentState == GameState.Paused)
        {
            // RESUME the game  
            currentState = GameState.Playing;
            Time.timeScale = 1f;  // Unfreeze everything
            Debug.Log("Game RESUMED");
        }

        Debug.Log($"Current state: {currentState}, TimeScale: {Time.timeScale}");
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("Returning to Main Menu - Resetting game state");

        //Reset all game state
        currentState = GameState.Menu;
        Time.timeScale = 1f;  // Unfreeze time

        //Reset timer
        timeRemaining = gameTimeLimit;
    }

    public void AddTime(float bonus)
    {
        timeRemaining += bonus;

        
        if (timeRemaining > maxTimeLimit)
            timeRemaining = maxTimeLimit;

        Debug.Log($" Time bonus! +{bonus}s (Total: {timeRemaining:F1}s, Cap: {maxTimeLimit}s)");
    }

    public void ResetTimer()
    {
        timeRemaining = gameTimeLimit;
        Debug.Log($" Timer reset to {gameTimeLimit}s!");
    }

    

}
