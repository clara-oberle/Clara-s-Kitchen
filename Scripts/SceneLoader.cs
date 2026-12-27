using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private GameSettings settings;
    [SerializeField] private FaderScript fader;

    private bool isLoading = false;
    private string spawnPointName;

    [SerializeField] private string kitchenStartSpawnPointName = "KitchenSpawnFromGarden";
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (settings == null)
            Debug.LogError("GameSettings object not found");

        if (fader == null)
            Debug.LogError("FaderScript reference is missing");
    }
    
    // tutorial button
    public void StartTutorialMode()
    {
        settings.mode = 2;
        GameManager.Instance.NewGame();
        StartCoroutine(LoadScene("Kitchen", kitchenStartSpawnPointName));
    }
    // easy button
    public void StartEasyMode()
    {
        settings.mode = 0;
        GameManager.Instance.NewGame();
        StartCoroutine(LoadScene("Kitchen", kitchenStartSpawnPointName));

    }
    // hard button
    public void StartHardMode()
    {
        // 1 for hard mode
        settings.mode = 1;
        GameManager.Instance.NewGame();
        StartCoroutine(LoadScene("Kitchen", kitchenStartSpawnPointName));
    }
    public void Load(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName, kitchenStartSpawnPointName));
    }

    public void LoadKitchenGarden(string sceneName, string spawnName)
    {
        spawnPointName = spawnName;
        StartCoroutine(LoadScene(sceneName, spawnPointName));
    }    
    
    IEnumerator LoadScene(string sceneName, string spawnPointName)
    {
        if (isLoading)
            yield break;

        isLoading = true;

        // Fade to the texture.
        float fadeTime = fader.BeginFade(1);
        yield return new WaitForSeconds(fadeTime);

        // Load the Kitchen scene.
        yield return SceneManager.LoadSceneAsync(sceneName);
        yield return null;

        // GameObject spawnPoint = GameObject.Find(spawnPointName);
        Transform spawnPoint = GameObject.Find(spawnPointName)?.transform;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Check whether both objects were found.
        if (spawnPoint == null)
        {
            Debug.LogError("Spawn point not found: " + spawnPointName);
        }
        else if (player == null)
        {
            Debug.LogError("Player not found!");
        }
        else
        {
            // Move the Player to the destination spawn point.
            Rigidbody rb = player.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.position = spawnPoint.position;
                rb.rotation = spawnPoint.rotation;
                rb.linearVelocity = Vector3.zero;
            }
            else
            {
                player.transform.position = spawnPoint.position;
                player.transform.rotation = spawnPoint.rotation;
            }
        }

        // Reveal the new scene.
        fader.BeginFade(-1);
        yield return new WaitForSeconds(fadeTime);

        isLoading = false;
    }
    
    // continue game button
    public void ContinueGame()
    {
        if (GameManager.Instance.LoadGame(out int savedMode))
        {
            settings.mode = savedMode;
            StartCoroutine(LoadScene("Kitchen", kitchenStartSpawnPointName));
        }
    }
}
