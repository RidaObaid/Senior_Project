using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(LevelManager), typeof(Settings), typeof(QuizManager))]
public class GameManager : MonoBehaviour
{
    [SerializeField] InputActionAsset actions;
    [SerializeField] Canvas pauseScreen;
    [SerializeField] int settingsScreenIndex;
    [SerializeField] int levelSelectionScreenIndex;
    [SerializeField] int mainMenuScreenIndex;
    [SerializeField] int quizScreenIndex;
    [SerializeField] int progressionScreenIndex;
    [SerializeField] Selectable[] pauseUIObjects;

    private InputAction pauseAction;
    private LevelManager levelManager;
    private bool isPaused;
    private SettingModifier[] pauseSettings;

    private void Awake()
    {
        //Using the singleton approach for the GameManager because it needs to be present in 
        int gameManagerCount = FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length;
        Debug.Log("GameManagerCount = " + gameManagerCount);
        if (gameManagerCount > 1)
        {
            Destroy(gameObject);
            return;
        } 
        else
        {
            DontDestroyOnLoad(this);
            pauseAction = actions.FindActionMap("Inf_Th_Fac").FindAction("PauseGame");
            levelManager = GetComponent<LevelManager>();
            Debug.Log("AWAKE <> GameManager instance: " + GetInstanceID());
        }
    }
   
    private void Start()
    {
        pauseScreen.enabled = false;
        pauseSettings = FindObjectsByType<SettingModifier>(FindObjectsSortMode.None);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Resume();
        if(FindAnyObjectByType<PlayerController>() != null)
        {
            Debug.Log("Scene got loaded and the player controller was found. You are able to pause");
            pauseAction.performed += Pause;
            pauseAction.Enable();
            AdjustSettingModfiers();
        }
        else
        {

            Debug.Log("Scene got loaded and the player controller was NOT found. You are NOT able to pause");
            pauseAction.Disable();
            pauseAction.performed -= Pause;
            isPaused = false;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void DisplayLevels()
    {
        //Displays the "Level Select" Screen
        Debug.Log("Select Level is being displayed!");
        SceneManager.LoadScene(levelSelectionScreenIndex);
    }

    public void Play()
    {
        //Loads the current level for the player. 
        //Take the scene index from the current level
        Debug.Log("PLAY <> GameManager instance: " + GetInstanceID());
        if(levelManager == null)
        {
            Debug.LogWarning("LevelManager is null! Will try again!");
            levelManager = GetComponent<LevelManager>();
            
        }
        if(levelManager == null)
        {
            Debug.LogError("LevelManager is still null!? The second time.");
            return;
        }
        int currentLvlIndex = levelManager.GetCurrentLevelSceneIndex();
        Debug.Log("Current level is being displayed! Level index: " + currentLvlIndex);
        SceneManager.LoadScene(currentLvlIndex);
    }

    public void Pause(InputAction.CallbackContext obj)
    { 
        if (isPaused)
        {
            Resume();
        }
        else
        {
            isPaused = true;
            pauseScreen.enabled = true;
            Time.timeScale = 0;
            Debug.Log("The World! Time has stopped!");
            foreach(Selectable selectable in pauseUIObjects)
            {
                selectable.interactable = true;
            }
        }
    }

    public void Resume()
    {
        isPaused = false;
        pauseScreen.enabled = false;
        Time.timeScale = 1;
        foreach (Selectable selectable in pauseUIObjects)
        {
            selectable.interactable = false;
        }
        Debug.Log("The World! Time has resumed!");
    }

    public void DisplayQuizMenu()
    {
        //Displays the "Quizzes" Screen
        Debug.Log("Quizzes are being displayed!");
        SceneManager.LoadScene(quizScreenIndex);
    }

    public void DisplayProgression()
    {
        //Displays the "Progression" Screen
        Debug.Log("Progress is being displayed!");
        SceneManager.LoadScene(progressionScreenIndex);
    }

    public void SettingsScreen()
    {
        //Displays the "Settings" Screen
        SceneManager.LoadScene(settingsScreenIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(mainMenuScreenIndex);
    }

    private void AdjustSettingModfiers()
    {
        foreach (SettingModifier modifier in pauseSettings)
        {
            modifier.AdjustElementUIValues();
        }
    }
}
