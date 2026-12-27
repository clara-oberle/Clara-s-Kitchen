using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{

    [SerializeField] UIManager UIManager;
    [SerializeField] GameSettings gameSettings;
    private GameManager gameManager;
    private GameState state;

    // game variables
    public float undercookedFraction;
    public float overcookedFraction;
    public int probCatEasy; // in the easy mode, the cat enters 1 out of 10 times to the kitchen --> 10% probability
    public int probCatHard; // in the hard mode, the cat enters 1 out of 6 times to the kitchen --> 16.6% probability

    public int milkPoints;  // how many points are lost bc of milk

    public int mode = 0; // easy is the default = 0, hard = 1, tutorial = 2

    // for spawning customers
    [SerializeField] private Transform customerStartPoint;
    [SerializeField] private Transform customerWaitingPoint;
    [SerializeField] private Transform customerEndPoint;

    [SerializeField] private List<OrderData> orderData;
    
    [SerializeField] private List<CustomerData> customersList;

    // for tutorial
    [SerializeField] private CustomerData tutorialCustomer;
    [SerializeField] private OrderData tutorialOrder;

    private Customer currentCustomer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        undercookedFraction = 0.75f;
        overcookedFraction = 2.5f;
        probCatEasy = 10;
        probCatHard = 6;
        milkPoints = 2;

        gameManager = GameManager.Instance;
        state = gameManager.GameState;

        // get settings from gameSettings from Boot scene
        gameSettings = FindFirstObjectByType<GameSettings>();
        mode = gameSettings.mode;

        // coming back from the garden in the middle of a round, customer is still waiting
        if (state.currentPhase == GamePhase.Preparing && state.currentCustomerData != null && mode != 2)
        {
            SpawnCustomer(state.currentCustomerData, true);
            UIManager.SetOrder(OrderText(state.currentOrder));
            return;
        }
        if (mode == 2)
        {
            StartCoroutine(TutorialStart());
            return;
        }
    }
    // Update is called once per frame
    void Update()
    {
        // update settings
        mode = gameSettings.mode;

        switch (state.currentPhase)
        {
            case (GamePhase.Spawning):
                Spawning();
                break;


            case (GamePhase.Arriving):
                // wait for customer to arrive and call OnCustomerArrive()
                break;

            case (GamePhase.Ordering):
                Ordering();
                break;

            case (GamePhase.Preparing):
                // wait for OnReceivingCake to be called to change to evaluating
                break;

            case (GamePhase.Evaluating):
                EvaluateCake();
                break;

            case (GamePhase.Leaving):
                // wait for OnFinishedCustomer to be called to change to CheckEnd
                break;

            case (GamePhase.CheckEnd):
                CheckEnd();
                break;
            case GamePhase.GameOver:
                // game is over, UI manages the panel
                break;
        }
        
    }
    // function called by oven to update the cake score before it resets timers
    // called by the oven
    IEnumerator TutorialStart()
    {
        UIManager.ShowMessage("Welcome to the tutorial!", 3f);
        yield return new WaitForSeconds(3f);

        // Set up the tutorial customer and order
        state.currentCustomerData = tutorialCustomer;
        state.currentOrder = tutorialOrder;

        // Spawn the customer
        SpawnCustomer(tutorialCustomer);
        state.currentPhase = GamePhase.Arriving;

        // Wait until the customer arrives and their order is displayed
        yield return new WaitUntil(() => state.currentPhase == GamePhase.Preparing);

        // Tutorial instructions
        UIManager.ShowMessage("Use the arrow keys to move around", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Move your mouse to look around and control the camera.", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Go to the ingredients and press E to pick them up.", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Add all the ingredients to the mixing bowl by pressing E again.", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Once you have added everything, press F to make the batter", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Take your batter to the oven (press E) and follow the interaction instructions.", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("Wait for your cake to bake. Be careful not to undercook or burn it!", 6f);
        yield return new WaitForSeconds(6f);

        UIManager.ShowMessage("There's a cat drinking milk, press R nearby to catch him!", 6f);
    }
    public void CakeScore(float timer, float cookingTime)
    {
        bool badBake = timer < cookingTime * undercookedFraction || timer > cookingTime * overcookedFraction;
        state.bakePenalty = badBake ? 3f : 0f;
    }

    // called by the bowl, just stores what went in
    public void BatterScore(List<IngredientsEnum> ingredientsIn)
    {
        state.currentCakeIngredients = new List<IngredientsEnum>(ingredientsIn);
    }
    
    // function called every time the milk is drank by the cat. It increments by quarters until it's empty (1).
    // hence, milk can only be drank once (completely) per game. 
    public float CatDrankMilk()
    {
        if(state.milkDrank < 1)
        {
            state.milkDrank += 0.25f;
        }
        return state.milkDrank;
    }
    void SpawnCustomer(CustomerData customer, bool alreadyWaiting = false)
    {
        currentCustomer = Instantiate(customer.Prefab, customerStartPoint.position, customerStartPoint.rotation);

        currentCustomer.StartCustomer(
            customerStartPoint,
            customerWaitingPoint,
            customerEndPoint,
            OnCustomerArrived,
            OnReceivingCake,
            OnCustomerFinished,
            alreadyWaiting
        );
    }
    void OnCustomerArrived()
    {
        state.currentPhase = GamePhase.Ordering;
        // UIManager.SetOrder("I want a cake!\nIngredients: sugar, eggs, milk and flour");
    }

    void OnReceivingCake()
    {
        state.currentPhase = GamePhase.Evaluating;
    }
    void OnCustomerFinished()
    {
        // The customer has left.
        // Later, this will trigger the next round.
        state.currentPhase = GamePhase.CheckEnd;
    }
    float ComputeCakeScore()
    {
        List<IngredientsEnum> ing = state.currentCakeIngredients;
        float milkPenalty = MilkPenalty();

        // missing core ingredients: score 0
        if (!ing.Contains(IngredientsEnum.Sugar) || !ing.Contains(IngredientsEnum.Flour)
            || !ing.Contains(IngredientsEnum.Egg) || !ing.Contains(IngredientsEnum.Milk))
            return 0f;

        float score = 10f;
        OrderData order = state.currentOrder;
        CustomerData customer = state.currentCustomerData;

        // if not all the required ingredients have been used by the player --> penalty
        if (order != null && !order.requiredIngredients.All(r => ing.Contains(r)))
            score -= 2f;

        // (hard mode only)
        if (mode == 1 && customer.allergies.Any(a => ing.Contains(a)))
            score = -4f;
        
        // -2 points for each disliked ingredient, +2 points for each liked ingredient
        score -= 2f * customer.dislikedIngredients.Count(d => ing.Contains(d));
        score += 2f * customer.likedIngredients.Count(l => ing.Contains(l));

        score -= state.bakePenalty;
        score -= milkPenalty;

        return Mathf.Clamp(score, 0f, 10f);
    }

    float MilkPenalty()
    {
        float penalty = state.milkDrank * milkPoints;

        if (state.milkDrank != 0)
            state.cakesAfterMilkDrank++;

        // reset after 1 cake in easy mode, 3 in hard mode, unless the cat drank all the milk
        int cakesToReset = (mode == 1) ? 3 : 1;
        if (state.cakesAfterMilkDrank >= cakesToReset && state.milkDrank < 1f)
        {
            state.milkDrank = 0f;
            state.cakesAfterMilkDrank = 0;
        }
        return penalty;
    }

    void EvaluateCake()
    {
        float score = ComputeCakeScore();
        int delta = score >= 8f ? 2 : score >= 5f ? 1 : score >= 4f ? -1 : -1;

        int id = (int)state.currentCustomerData.friendID;
        state.friendship[id] = Mathf.Clamp(state.friendship[id] + delta, 0, 10);

        string sign = delta > 0 ? "+" : "";
        // particles --> if customer is satisfied with the order, heart particles appear
        if (delta > 0)
        {
            currentCustomer.playParticles();
        }

        UIManager.ShowMessage(state.currentCustomerData.customerName + ": " + state.friendship[id] + " (" + sign + delta + ")", 5f);

        // reset the cake facts for the next round
        state.currentCakeIngredients.Clear();
        state.bakePenalty = 0f;

        state.currentPhase = GamePhase.Leaving;
    }
    void Spawning()
    {
        // easy mode, we will always spawn the same customer
        if (mode == 0)
        {
            // if we already have data of a current customer, it means we have already played some rounds
            // otherwise, first round, we have to pick one customer randomly
            if (!state.currentCustomerData)
            {
                if (state.loadedFriendId >= 0)
                {
                    state.currentCustomerData = customersList.First(c => (int)c.friendID == state.loadedFriendId);
                }                    
                else
                {
                    int randomNumber = Random.Range(0, customersList.Count);
                    state.currentCustomerData = customersList[randomNumber];
                }
                    
            }            
            SpawnCustomer(state.currentCustomerData);
            state.currentPhase = GamePhase.Arriving;
        }
        else if(mode == 1)
        {
            // we'll pick a random customer from the remaining customers list
            // once a customer has reached level 10, they are removed from the list            

            List<CustomerData> remaining = customersList.Where(c => !state.finishedFriends.Contains(c.friendID)).ToList();
            if (remaining.Count == 0) return;
            state.currentCustomerData = remaining[Random.Range(0, remaining.Count)];

            SpawnCustomer(state.currentCustomerData);
            state.currentPhase = GamePhase.Arriving;            
        }
    }
    void Ordering()
    {
        if (mode == 2)
        {
            state.currentOrder = tutorialOrder;
            UIManager.SetOrder(OrderText(state.currentOrder));
            state.currentPhase = GamePhase.Preparing;
            return;
        }

        // the order complexity will depend on the friendhsip level --> more friendship --> more complex cakes
        int friendship = GetCurrentFriendshipLevel();

        List<OrderData> possibleCakes = new List<OrderData>();

        foreach (OrderData order in orderData)
        {
            // Simple orders are always available.
            bool friendshipAllowsOrder;
            if (order.difficulty == 0)
            {
                friendshipAllowsOrder = true;
            }
            // difficulty 1 for frienship greater that 6, difficulty 2 for friendship greater than 8
            else if (order.difficulty == 1 && friendship >= 6 || order.difficulty == 2 && friendship >= 8)
            {
                friendshipAllowsOrder = true;
            }
            else
            {
                friendshipAllowsOrder = false;
            }

             // Garden fruit orders are only available in Hard mode.
            bool gardenAllowsOrder = !order.needGardenFruit || mode == 1;

            if (friendshipAllowsOrder && gardenAllowsOrder)
            {
                possibleCakes.Add(order);
            }
        }

        if (possibleCakes.Count == 0)
        {
            Debug.LogError("No available orders for this customer!");
            return;
        }

        int randomIndex = Random.Range(0, possibleCakes.Count);

        state.currentOrder = possibleCakes[randomIndex];

        UIManager.SetOrder(OrderText(state.currentOrder));

        state.currentPhase = GamePhase.Preparing;
    }
    string OrderText(OrderData o)
    {
        return "I want a " + o.orderName + "!\nRequired ingredients: " + string.Join(", ", o.requiredIngredients);
    }
    void CheckEnd()
    {
        if (mode == 2)
        {
            // display difficulty menu
            UIManager.TutorialOver();
            return;
        }

        state.roundNumber++;
        int level = GetCurrentFriendshipLevel();

        // if the level of friendship is 0, the player has lost the game
        if (level <= 0)
        {
            state.currentPhase = GamePhase.GameOver;
            UIManager.HasLost();
            return;
        }

        if (level >= 10)
        {
            if (mode == 0)
            {
                state.currentPhase = GamePhase.GameOver;
                UIManager.HasWon();
                return;
            }
            if (mode == 1)
            {
                state.finishedFriends.Add(state.currentCustomerData.friendID);
                if (state.finishedFriends.Count >= customersList.Count)
                {
                    state.currentPhase = GamePhase.GameOver;
                    UIManager.HasWon();
                    return;
                }
            }
        }

        state.currentPhase = GamePhase.Spawning;
    }
    int GetCurrentFriendshipLevel()
    {
        if (state.currentCustomerData == null) return 0;
        return state.friendship[(int)state.currentCustomerData.friendID];
    }

    public string CurrentFrienship()
    {
        if (mode == 2) return "No friendships in tutorial mode";
        if (mode == 0)
        {
            if (state.currentCustomerData == null) return "No customer yet";
            return state.currentCustomerData.customerName + ": " + GetCurrentFriendshipLevel();
        }
        return "Clara: " + state.friendship[(int)FriendID.Clara] +
               "\nPaula: " + state.friendship[(int)FriendID.Paula] +
               "\nCris: " + state.friendship[(int)FriendID.Cris];
    }    
}
