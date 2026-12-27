using UnityEngine;

public class ObjectGrab : MonoBehaviour
{
    private Rigidbody rb;
    private Collider[] colliders;

    public IngredientsEnum ingredientType;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public void Grab(Transform grabPoint)
    {
        // physics stops controlling it
        rb.isKinematic = true;
        // not pushing the player
        foreach (Collider c in colliders) c.enabled = false;
        transform.SetParent(grabPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        transform.SetParent(null);
        foreach (Collider c in colliders) c.enabled = true;
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
    }
}