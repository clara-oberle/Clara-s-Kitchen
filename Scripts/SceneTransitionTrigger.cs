using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class SceneTransitionTrigger : MonoBehaviour
{
    [SerializeField] UIManager UIManager;
    [SerializeField] SceneLoader sceneLoader;
    [SerializeField] private bool kitchenScene = true;
    [SerializeField] GameSettings gameSettings;



    private bool playerNearby = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(sceneLoader == null)
        {
            sceneLoader = FindAnyObjectByType<SceneLoader>();
        }
        gameSettings = FindFirstObjectByType<GameSettings>();
    }
    private void OnTriggerEnter(Collider other)
    {
        // only gets activated by player
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // garden only available in hard mode
        if(gameSettings.mode == 1)
        {
            playerNearby = true; 
            if (kitchenScene)
                UIManager.ShowMessage("Press X to go to Garden", 3f);
            else
                UIManager.ShowMessage("Press X to go to Kitchen", 3f);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        // when player is nearby and they press X, they go to garden or kitchen
        if (other.CompareTag("Player") && playerNearby && Input.GetKeyDown(KeyCode.X))
        {
            if(gameSettings.mode != 1)
            {
                UIManager.ShowHint("Garden only available in hard mode");
                UIManager.HideHint(3f);
            }
            else
            {
                if (kitchenScene)
                {
                    // can only go to the garden while preparing cake
                    if (GameManager.Instance.GameState.currentPhase != GamePhase.Preparing)
                    {
                        UIManager.ShowMessage("Serve your customer first", 2f);
                        return;
                    }
                    sceneLoader.LoadKitchenGarden("Garden", "GardenSpawnFromKitchen");
                }
                else
                {
                    sceneLoader.LoadKitchenGarden("Kitchen", "KitchenSpawnFromGarden");
                }
            }
            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;
    }
}
