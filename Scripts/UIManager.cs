using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TMP_Text messageText;
    public TMP_Text hintText;
    public TMP_Text instructionsText;
    public TMP_Text ingredientsText;
    public TMP_Text frienshipText;

    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject victoryMenu;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] GameObject optionsMenu;
    [SerializeField] Toggle musicOn;
    [SerializeField] Slider musicVolume;
    [SerializeField] GameObject friendshipScoreMenu;
    [SerializeField] GameObject tutorialMenu;
    [SerializeField] Button saveGame;

    private bool isPaused = false;
    private bool isScore = false;

    [SerializeField] SceneLoader sceneLoader;
    [SerializeField] GameSettings gameSettings;
    [SerializeField] AudioManager audioManager;
    [SerializeField] GameController gameController;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
        gameSettings = FindFirstObjectByType<GameSettings>();
        audioManager = FindFirstObjectByType<AudioManager>();
        gameController = FindFirstObjectByType<GameController>();

        messageText.text = "";
        // frienshipText.text = "";
        pauseMenu.SetActive(false);
        isPaused = false;
        victoryMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        optionsMenu.SetActive(false);
        friendshipScoreMenu.SetActive(false);
        isScore = false;
        tutorialMenu.SetActive(false);

        musicOn.SetIsOnWithoutNotify(gameSettings.musicOn);
        musicVolume.SetValueWithoutNotify(gameSettings.musicVolume);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.N))
        {
            if (isScore)
            {
                HideScorePanel();
            }
            else
            {
                ShowScorePanel();
            }
        }
    }
    // top right of the screen
    public void SetOrder(string message)
    {
        instructionsText.text = message;
    }
    public void HideOrder(float seconds)
    {
        StartCoroutine(HideMessage(instructionsText, seconds));
    }

    // bottom center
    public void ShowHint(string message)
    {
        hintText.text = message;
    }
    public void HideHint(float seconds)
    {
        StartCoroutine(HideMessage(hintText, seconds));
    }
    // center of the screen
    public void ShowMessage(string message, float seconds)
    {
        messageText.text = message;
        StartCoroutine(HideMessage(messageText, seconds));
    }
    public void ShowIngredientName(string message)
    {
        ingredientsText.text = message;
    }
    public void HideIngredientName()
    {
        StartCoroutine(HideMessage(ingredientsText, 0f));
    }
    IEnumerator HideMessage(TMP_Text textVariable, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        textVariable.text = "";
    }
    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(false);
        saveGame.enabled = false;
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void HasWon()
    {
        SaveSystem.Delete();
        victoryMenu.SetActive(true);
        Time.timeScale = 0f;        
    }
    public void HasLost()
    {
        SaveSystem.Delete();
        gameOverMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void MainMenu()
    {
        if (sceneLoader)
        {
            Time.timeScale = 1f;
            isPaused = false;
            sceneLoader.Load("Start");
        }
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void OptionsMenu()
    {
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);     
        if(gameSettings.mode != 2)
        {
            saveGame.enabled = true;
            ShowMessage("Game Saved", 3f);
        }
        else
        {
            saveGame.enabled = false;
        }
    }
    public void BackButton()
    {
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(true);
        saveGame.enabled = false;
    }

    // function called when music is changed through pressing M
    public void ChangeToggle()
    {
        musicOn.SetIsOnWithoutNotify(gameSettings.musicOn);
    }
    //function called when toggle is clicked
    public void ToggleMusic()
    {
        if (musicOn.isOn)
        {
            gameSettings.musicOn = true;            
        }
        else
        {
            gameSettings.musicOn = false;
        }
        audioManager.OptionsMusic();
        gameSettings.UpdateSettings();
    }

    public void ChangeVolume()
    {
        gameSettings.musicVolume = musicVolume.value;
        audioManager.ChangeVolume();
    }
    public void HideScorePanel()
    {
        friendshipScoreMenu.SetActive(false);
        isScore = false;
    }
    public void ShowScorePanel()
    {
        frienshipText.text = gameController.CurrentFrienship();
        friendshipScoreMenu.SetActive(true);
        isScore = true;
    }

    public void TutorialOver()
    {
        tutorialMenu.SetActive(true);
    }

    public void SaveGame()
    {
        GameManager.Instance.SaveGame(gameSettings.mode);
    }
}
