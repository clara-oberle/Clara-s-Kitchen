using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CustomerData", menuName = "Scriptable Objects/CustomerData")]
public class CustomerData : ScriptableObject
{
    public string customerName;
    public FriendID friendID;
    public Customer Prefab;
    public List<IngredientsEnum> allergies;
    public List<IngredientsEnum> likedIngredients;
    public List<IngredientsEnum> dislikedIngredients;
}

public enum FriendID
{
    Clara,
    Cris,
    Paula
}
