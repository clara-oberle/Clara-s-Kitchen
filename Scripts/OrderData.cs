using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "OrderData", menuName = "Scriptable Objects/OrderData")]
public class OrderData : ScriptableObject
{
    public string orderName;
    public List<IngredientsEnum> requiredIngredients;
    public List<IngredientsEnum> optionalIngredients;
    public int difficulty;      // 0 for simple cake (4 ingredients), 1 for simple cakes with additional ingredients (artificial color), 2 for cake with fruit
    public bool needGardenFruit;
}
