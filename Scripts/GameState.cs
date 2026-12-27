using System.Collections.Generic;

[System.Serializable]
// Serializable = capable of being converted into a format (like a stream of bytes, JSON, or XML)
// that can be saved to storage or sent over a network, and later reconstructed back into its original form

public class GameState
{
    public int[] friendship = { 5, 5, 5 };                          // index = (int)FriendID: Clara 0, Cris 1, Paula 2
    public List<FriendID> finishedFriends = new List<FriendID>();   // hard mode: friends who reached 10

    public int roundNumber = 0;              // number of customers served, one per round
    
    public CustomerData currentCustomerData;    // current customer
    public OrderData currentOrder;          // current order being served
    public GamePhase currentPhase = GamePhase.Spawning;

    // cake facts, filled by the bowl and the oven, used once in EvaluateCake
    public List<IngredientsEnum> currentCakeIngredients = new List<IngredientsEnum>();
    public float bakePenalty = 0f;

    public float milkDrank = 0f;             // will be used to count the fraction of milk drank
    public int cakesAfterMilkDrank = 0;     // variable used to count how many cakes are made after the cat drank milk
    
    public int loadedFriendId = -1;   // friend to spawn in the first round after loading (easy mode)                                            
}