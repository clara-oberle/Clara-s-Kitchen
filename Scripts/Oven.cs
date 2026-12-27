using UnityEngine;
using UnityEngine.UI;

public class Oven : MonoBehaviour
{
    [SerializeField] private PlayerPickUpDrop player;
    [SerializeField] private GameController gameController;
    [SerializeField] private AudioSource ovenWorking;
    [SerializeField] private AudioSource ovenDing;
    [SerializeField] private UIManager UIManager;

    [SerializeField] private GameObject cake;

    public Light ovenLight;

    private bool batterInOven = false;
    private bool soundDingMade = false;

    public float minDistance = 0.7f;

    // timer
    public float timer;
    public float cookingTime = 20.0f;
    public Image imageClock;

    // particles
    [SerializeField] private ParticleSystem ovenSteam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerController.Instance.GetComponent<PlayerPickUpDrop>();

        ovenLight.enabled = false;
        timer = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (batterInOven)
        {
            Timer();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!batterInOven)
            {
                if(player.held != null)
                {
                    // get distances
                    Vector3 positionOven = transform.position;
                    Vector3 positionBatter = player.held.transform.position;

                    // check whether the ingredient is close to the bowl
                    if (Vector3.Distance(positionOven, positionBatter) < minDistance && player.held.ingredientType == IngredientsEnum.Batter)
                    {
                        OvenOn();
                        UIManager.ShowHint("Batter in the oven.\nKeep an eye on the timer!");
                    }
                }
                
            }
            else if (Vector3.Distance(transform.position, player.transform.position) < (minDistance + 0.5f))
            {
                OvenOff();
                UIManager.ShowHint("Cake done!. Bring it to the customer.");
            }
        }
    }
    public void Timer()
    {
        timer += Time.deltaTime;
        imageClock.fillAmount = timer / cookingTime;

        if (timer < (cookingTime * gameController.undercookedFraction))
        {
            imageClock.color = Color.white;
        }
        else if (timer > (cookingTime * gameController.overcookedFraction))
        {
            imageClock.color = Color.red;
        }
        else
        {
            imageClock.color = Color.green;
            if (!soundDingMade)
            {
                ovenDing.Play();
                soundDingMade = true;
            }

        }
    }

    public void OvenOn()
    {
        UIManager.HideIngredientName();
        Destroy(player.held.gameObject);
        player.held = null;

        ovenLight.enabled = true;
        ovenWorking.Play();

        batterInOven = true;

        // enable timerclock
        timer = 0.0f;
        imageClock.fillAmount = 0f;
        imageClock.enabled = true;

        // start particles
        ovenSteam.Play();
    }

    public void OvenOff()
    {
        // sounds and lights
        ovenLight.enabled = false;
        ovenWorking.Stop();

        // particles
        ovenSteam.Stop();
        
        // reset variables
        batterInOven = false;
        imageClock.enabled = false;
        soundDingMade = false;
        
        gameController.CakeScore(timer, cookingTime);

        // instatiate cake
        Instantiate(cake, transform.position, transform.rotation);

    }
}
