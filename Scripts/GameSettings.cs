using UnityEngine;

public class GameSettings : MonoBehaviour
{
    // default values
    public int mode = 0; // 0 for easy mode, 1 for hard, 2 for tutorial
    public bool musicOn = true;
    public float musicVolume;
    

    void Start()
    {
        
    }
    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        // load values
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        musicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
    }

    void Update()
    {
        
    }
    public void UpdateSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetInt("MusicOn", musicOn ? 1 : 0);        
        PlayerPrefs.Save();
    }
}
