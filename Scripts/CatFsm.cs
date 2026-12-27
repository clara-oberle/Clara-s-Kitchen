using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public enum CatState
{
    Waiting,
    GoToMilk,
    StealMilk,
    Flee,
    Wander
}

public class CatFsm : MonoBehaviour
{
    [SerializeField] NavMeshAgent catAgent;
    [SerializeField] GameObject player;
    [SerializeField] Animator animator;
    
    [SerializeField] Transform drinkingMilkPoint;
    [SerializeField] Transform waitingStartPoint;

    [SerializeField] GameSettings gameSettings;
    [SerializeField] GameController gameController;

    private GameManager gameManager;

    // for probability calculation
    public float timeIntervalWaiting = 5f;
    private float timerWaiting;

    // for drinking milk time
    public float timeIntervalDrinkMilk = 20f;
    private float timerDrinkMilk;

    // waiting time between last cat appearance and next probability calculation
    public float timeIntervalAppearance = 40f;
    private float timerFlee;

    public float minDistanceCatchCat = 1.5f; // minimum distance the player must be to the cat to catch when it is drinking milk

    private CatState catState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        catState = CatState.Waiting;
        catAgent.Warp(waitingStartPoint.position);

        gameSettings = FindFirstObjectByType<GameSettings>();
        gameManager = GameManager.Instance;

        timerWaiting = 0f;
        timerDrinkMilk = 0f;
        timerFlee = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Speed", catAgent.velocity.magnitude);
        switch (catState)
        {
            case CatState.Waiting:
                
                ProbabilityCatAppears();
                // look how to make the cat walk around a given perimeter

                break;
            case CatState.GoToMilk:
                MoveCatToMilk();
                break;
            case CatState.StealMilk:
                DrinkMilk();
                break;
            case CatState.Flee:
                CatWaiting();
                break;
            case CatState.Wander:
                break;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            CatchCat();
        }

    }

    void ProbabilityCatAppears()
    {
        // every 5 seconds we calculate the probability for the cat to enter the kitchen
        timerWaiting += Time.deltaTime;
        if (timerWaiting >= timeIntervalWaiting)
        {
            int randomNumber;
            // if easy mode --> 1 out of 10 times
            if (gameSettings.mode == 0)
            {
                randomNumber = Random.Range(0, gameController.probCatEasy);
            }
            else if (gameSettings.mode == 1)
            {
                randomNumber = Random.Range(0, gameController.probCatHard);
            }
            else
            {
                // the cat will always appear in the tutorial
                randomNumber = 1;
            }

            // if the random number == 1, i.e the cat goes to steal milk.
            if (randomNumber == 1 && gameManager.GameState.milkDrank < 1)
            {
                catState = CatState.GoToMilk;
            }
            // restart timer
            timerWaiting = 0f;
        }
    }
    void MoveCatToMilk()
    {
        catAgent.isStopped = false;
        catAgent.SetDestination(drinkingMilkPoint.position);

        // check whether it has arrived
        if (!catAgent.pathPending)
        {
            if (catAgent.remainingDistance <= catAgent.stoppingDistance)
            {
                catAgent.isStopped = true;
                timerDrinkMilk = 0f;
                catState = CatState.StealMilk;
                
            }
        }
    }
    void DrinkMilk()
    {
        timerDrinkMilk += Time.deltaTime;

        // every 20 seconds, the cat drinks 25% of the milk
        if(timerDrinkMilk > timeIntervalDrinkMilk)
        {
            timerDrinkMilk = 0f;
            float milkDrank =  gameController.CatDrankMilk();
            
            // if the cat drinks all the milk, it flees = goes back to waiting after x seconds. 
            if(milkDrank == 1)
            {
                catAgent.isStopped = false;
                timerFlee = 0f;
                catState = CatState.Flee;
                Debug.Log("Cat drunk all milk");
            }
        }

    }
    void CatWaiting()
    {
        catAgent.isStopped = false;
        catAgent.SetDestination(waitingStartPoint.position);

        // check whether it has arrived
        if (!catAgent.pathPending)
        {
            if (catAgent.remainingDistance <= catAgent.stoppingDistance)
            {                
                catAgent.isStopped = true;
                timerFlee += Time.deltaTime;

                // if the cat hasn't drank all of the milk, it will wait x seconds before starting to calculate again the probability that it enters
                if (gameManager.GameState.milkDrank != 1)
                {
                    if (timerFlee > timeIntervalAppearance)
                    {
                        timerFlee = 0f;
                        catState = CatState.Waiting;
                    }
                }
                else
                {
                    // cat won't drink milk again
                    catState = CatState.Wander;
                }
            }
        }
    }
    // function that implements the catching of the cat
    void CatchCat()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Vector3 playerPosition = player.transform.position;
        Vector3 catPosition = catAgent.transform.position;
        playerPosition.y = 0;
        catPosition.y = 0;

        // if player is nearby the cat when it is drinking milk
        if (Vector3.Distance(playerPosition, catPosition) <= minDistanceCatchCat && catState == CatState.StealMilk)
        {
            catAgent.isStopped = false;
            timerFlee = 0f;
            catState = CatState.Flee;
        }
    }
}

