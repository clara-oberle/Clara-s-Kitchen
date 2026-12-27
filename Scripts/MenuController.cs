using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI initialText1;
    [SerializeField] TextMeshProUGUI initialText2;
    [SerializeField] TextMeshProUGUI initialText3;

    [SerializeField] Button tutorialButton;
    [SerializeField] Button playButton;
    [SerializeField] Button optionsButton;
    [SerializeField] Button quitButton;
    [SerializeField] Button continueButton;

    [SerializeField] Button easyButton;
    [SerializeField] Button hardButton;

    [SerializeField] Button skipButton;

    [SerializeField] GameObject optionsPanel;
    [SerializeField] Toggle musicOn;
    [SerializeField] Slider musicVolume;

    public float readingSeconds = 8f;
    public float fadeDuration = 1.5f;
    private Coroutine introCoroutine;

    // for buttons
    [SerializeField] SceneLoader sceneLoader;
    [SerializeField] GameSettings gameSettings;
    [SerializeField] AudioManager audioManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoader = FindFirstObjectByType<SceneLoader>();
        gameSettings = FindFirstObjectByType<GameSettings>();
        audioManager = FindFirstObjectByType<AudioManager>();

        title.enabled = true;
        initialText1.enabled = false;
        initialText2.enabled = false;
        initialText3.enabled = false;

        playButton.gameObject.SetActive(false);
        tutorialButton.gameObject.SetActive(false);
        optionsButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);

        easyButton.gameObject.SetActive(false);
        hardButton.gameObject.SetActive(false);

        skipButton.gameObject.SetActive(true);

        optionsPanel.SetActive(false);

        introCoroutine = StartCoroutine(DisplayInitialText());


    }
    IEnumerator DisplayInitialText()
    {
        title.enabled = true;

        // Fade initial text 1 in, wait for reading, fade out
        yield return StartCoroutine(FadeText(initialText1, 0, 1));
        yield return new WaitForSeconds(readingSeconds);
        yield return StartCoroutine(FadeText(initialText1, 1, 0));

        // Fade initial text 2 in, wait for reading, fade out
        yield return StartCoroutine(FadeText(initialText2, 0, 1));
        yield return new WaitForSeconds(readingSeconds);
        yield return StartCoroutine(FadeText(initialText2, 1, 0));

        // fade initial text 3 and buttons appear.
        yield return StartCoroutine(FadeText(initialText3, 0, 1));

        playButton.gameObject.SetActive(true);
        tutorialButton.gameObject.SetActive(true);
        optionsButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);

        if (SaveSystem.HasSave())
        {
            continueButton.gameObject.SetActive(true);
        }
    }

    // function used to fade text
    IEnumerator FadeText(TextMeshProUGUI text, float startAlpha, float endAlpha)
    {
        float elapsedTime = 0;

        Color color = text.color;
        color.a = startAlpha;
        text.color = color;

        text.enabled = true;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);

            color.a = alpha;
            text.color = color;

            yield return null;
        }

        color.a = endAlpha;
        text.color = color;

        if (endAlpha == 0)
            text.enabled = false;
    }
    public void HideMainMenuPanel()
    {
        // hide text
        StartCoroutine(FadeText(initialText3, 1, 0));

        // hide main menu buttons
        playButton.gameObject.SetActive(false);
        tutorialButton.gameObject.SetActive(false);
        optionsButton.gameObject.SetActive(false);
        quitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
    }
    public void DisplayDifficultyPanel()
    {
        HideMainMenuPanel();
        // active difficulty buttons
        easyButton.gameObject.SetActive(true);
        hardButton.gameObject.SetActive(true);
    }
    public void DisplayOptionsPanel()
    {
        // to do
        HideMainMenuPanel();

        optionsPanel.SetActive(true);

    }
    // buttons handling
    public void PlayButton()
    {
        DisplayDifficultyPanel();
    }

    public void OptionsButton()
    {
        DisplayOptionsPanel();
    }
    public void TutorialButton()
    {
        sceneLoader.StartTutorialMode();
    }

    public void EasyButton()
    {
        sceneLoader.StartEasyMode();
    }

    public void HardButton()
    {
        sceneLoader.StartHardMode();
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void SkipIntro()
    {
        if (introCoroutine != null)
            StopCoroutine(introCoroutine);

        title.enabled = true;
        initialText1.enabled = false;
        initialText2.enabled = false;
        initialText3.enabled = true;

        playButton.gameObject.SetActive(true);
        tutorialButton.gameObject.SetActive(true);
        optionsButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);

        if (SaveSystem.HasSave())
        {
            continueButton.gameObject.SetActive(true);
        }
    }

    public void BackButton()
    {
        optionsPanel.SetActive(false);

        playButton.gameObject.SetActive(true);
        tutorialButton.gameObject.SetActive(true);
        optionsButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);

        if (SaveSystem.HasSave())
        {
            continueButton.gameObject.SetActive(true);
        }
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

    public void ContinueGame()
    {
        sceneLoader.ContinueGame();
    }
}
