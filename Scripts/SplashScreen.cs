using UnityEngine;

public class SplashScreen : MonoBehaviour
{
    public AudioSource ovenDing;

    public SceneLoader sceneLoader;

    private void Awake()
    {
        ovenDing = GetComponent<AudioSource>();
        sceneLoader = FindFirstObjectByType<SceneLoader>();

    }

    public void PlayDing()
    {
        ovenDing.Play();
    }

    public void FinishSplash()
    {
        sceneLoader.Load("Start");
    }
}
