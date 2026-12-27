using UnityEngine;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    [SerializeField] GameSettings gameSettings;
    private AudioSource backgroundMusic;
    [SerializeField] UIManager uiManager;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        gameSettings = FindFirstObjectByType<GameSettings>();

        if (uiManager == null)
        {
            uiManager = FindAnyObjectByType<UIManager>();
        }

        backgroundMusic = GetComponent<AudioSource>();
        backgroundMusic.mute = !gameSettings.musicOn;

        if (!backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(uiManager == null)
        {
            uiManager = FindAnyObjectByType<UIManager>();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (gameSettings.musicOn)
            {
                MusicOff();                
            }
            else
            {
                MusicOn();
            }
        }
    }

    void MusicOff()
    {
        gameSettings.musicOn = false;
        backgroundMusic.mute = true;

        if (uiManager)
        {
            uiManager.ShowMessage("Music paused", 3f);
            uiManager.ChangeToggle();
        }
        
        gameSettings.UpdateSettings();
    }

    void MusicOn()
    {
        gameSettings.musicOn = true;
        backgroundMusic.mute = false;

        if (uiManager)
        {
            uiManager.ShowMessage("Music playing", 3f);
            uiManager.ChangeToggle();
        }
            
       
        gameSettings.UpdateSettings();
    }
    // music changed through options panel
    public void OptionsMusic()
    {
        backgroundMusic.mute = !gameSettings.musicOn;
    }

    public void ChangeVolume()
    {
        backgroundMusic.volume = gameSettings.musicVolume;
        gameSettings.UpdateSettings();
    }
}
