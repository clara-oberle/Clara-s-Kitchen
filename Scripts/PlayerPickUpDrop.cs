using UnityEngine;

public class PlayerPickUpDrop : MonoBehaviour
{
    // serializeField makes the variable visible in the inspector but not for other scripts (they can't alter it)
    [SerializeField] private LayerMask pickupLayerMask;
    [SerializeField] private Transform objectGrabPointTransform;
    [SerializeField] private float pickupHeight = 0.1f;

    // for text
    [SerializeField] private UIManager UIManager;


    [SerializeField] private float pickupRadius = 1.5f;

    public ObjectGrab held;

    // to prevent ingredients from going through walls
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float wallCheckRadius = 0.2f;
    [SerializeField] private float wallOffset = 0.3f;
    private Vector3 grabPointOffset;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grabPointOffset = objectGrabPointTransform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (held != null)
        {
            UpdateGrabPoint();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (held != null)
            {
                DropObject();
            }
            else
            {
                GrabObject();
            }
        }
    }
    // function used to see a sphere in the scene tab, allows to see at hwat distance can objects be grabbed.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * pickupHeight, pickupRadius);
        // Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.1f, pickupRadius);
    }

    // this method prevents the ingredients from going through walls (since I disable the colliders in grab)
    void UpdateGrabPoint()
    {
        Vector3 origin = transform.position + Vector3.up * pickupHeight;
        Vector3 desiredPosition = transform.TransformPoint(grabPointOffset);

        Vector3 direction = desiredPosition - origin;
        float distance = direction.magnitude;

        if (distance > 0f && Physics.SphereCast(origin, wallCheckRadius, direction.normalized, out RaycastHit hit, distance, wallLayer))
        {
            objectGrabPointTransform.position = hit.point - direction.normalized * wallOffset;
        }
        else
        {
            objectGrabPointTransform.position = desiredPosition;
        }
    }
    void DropObject()
    {
        FindUIManager();
        held.Drop();
        UIManager.HideIngredientName();
        held = null;
    }
    void GrabObject()
    {
        // Sphere centred at waist height, not at the feet
        Vector3 center = transform.position + Vector3.up * pickupHeight;

        Collider[] hits = Physics.OverlapSphere(center, pickupRadius, pickupLayerMask);

        ObjectGrab closestGrab = null;
        Dispenser closestDispenser = null;

        float bestDistance = float.MaxValue;

        foreach (Collider c in hits)
        {
            float d = Vector3.Distance(center, c.transform.position);

            if (d >= bestDistance) continue;

            // Check if this object is a dispenser
            Dispenser dispenser = c.GetComponentInParent<Dispenser>();

            if (dispenser != null)
            {
                closestDispenser = dispenser;
                closestGrab = null;
                bestDistance = d;
                continue;
            }

            // Otherwise, check if it is an object that can be picked up
            ObjectGrab grab = c.GetComponentInParent<ObjectGrab>();

            if (grab != null)
            {
                closestGrab = grab;
                closestDispenser = null;
                bestDistance = d;
            }
        }

        // If closest object is a dispenser --> create an ingredient (egg, flour, etc)
        if (closestDispenser != null)
        {
            held = closestDispenser.Dispense(objectGrabPointTransform);
        }
        // Else, pick up the existing object
        else if (closestGrab != null)
        {
            closestGrab.Grab(objectGrabPointTransform);
            held = closestGrab;
        }

        
        if (held != null)
        {
            FindUIManager();
            UIManager.ShowIngredientName(held.ingredientType.ToString());
        }
    }
    void FindUIManager()
    {
        if (UIManager == null)
            UIManager = FindFirstObjectByType<UIManager>();
    }
}
