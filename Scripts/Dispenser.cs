using UnityEngine;

public class Dispenser : MonoBehaviour
{
    [SerializeField] private ObjectGrab ingredientPrefab;   // ingredient prefab with ObjectGrab script
    [SerializeField] private string displayName;  // for the hint text

    public string DisplayName => displayName;

    // called by the player when pressing E with empty hands
    public ObjectGrab Dispense(Transform grabPoint)
    {
        // create new ingredient instance
        ObjectGrab item = Instantiate(ingredientPrefab, grabPoint.position, grabPoint.rotation);
        item.Grab(grabPoint);
        return item;
    }
}