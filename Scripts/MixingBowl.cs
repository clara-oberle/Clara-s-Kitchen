using System.Collections.Generic;
using UnityEngine;

public class MixingBowl : MonoBehaviour
{
    private List<IngredientsEnum> ingredientsIn = new List<IngredientsEnum>();

    // reference to the grabed object by the player
    [SerializeField] private PlayerPickUpDrop player;
    [SerializeField] private UIManager UIManager;

    [SerializeField] GameController gameController;

    public float minDistanceIngredient = 0.7f;
    public float minDistancePlayer = 1.2f;
    // public int numIngredients = 4;

    [SerializeField] private GameObject batter;

    // particles
    [SerializeField] private ParticleSystem dustFlour;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerController.Instance.GetComponent<PlayerPickUpDrop>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && player.held != null)
        {
            AddIngredient();   
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            GetBatter();
        }
    }

    void AddIngredient()
    {
        // get distances
        Vector3 positionBowl = transform.position;
        Vector3 positionPickupObject = player.held.transform.position;

        // check whether the ingredient is close to the bowl
        if (Vector3.Distance(positionBowl, positionPickupObject) < minDistanceIngredient)
        {
            IngredientsEnum type = player.held.ingredientType;
            if(type != IngredientsEnum.Batter && type != IngredientsEnum.Cake)
            {
                if(type == IngredientsEnum.Flour)
                {
                    dustFlour.Play();
                }

                ingredientsIn.Add(player.held.ingredientType);

                // hide ingredient name
                UIManager.HideIngredientName();

                Destroy(player.held.gameObject);
                player.held = null;
            }
            
        }
    }
    void GetBatter()
    {
        Vector3 positionBowl = transform.position;
        Vector3 positionPlayer = player.transform.position;

        // get batter if player is nearby and bowl is not empty
        if(Vector3.Distance(positionBowl, positionPlayer) < minDistancePlayer && ingredientsIn.Count > 0)
        {
            Instantiate(batter, transform.position, transform.rotation);
            // Destroy(gameObject);

            // precalculate the score
            gameController.BatterScore(ingredientsIn);
            ingredientsIn.Clear();            
        }
    }
        
}
