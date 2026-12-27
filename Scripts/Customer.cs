using UnityEngine;
using UnityEngine.UI;

public enum CustomerStates
{
    Arriving,
    Waiting,
    Leaving
}

public class Customer : MonoBehaviour
{
    // points in kitchen the customer must go to
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform waitingPoint;
    [SerializeField] private Transform endPoint;

    [SerializeField] private UIManager UIManager;

    // for cake grabing
    [SerializeField] private PlayerPickUpDrop player;
    [SerializeField] private float minDistance = 2f;

    private CustomerStates state;
    private System.Action onCustomerArrived;
    private System.Action onReceivingCake;
    private System.Action onCustomerFinished;
    private bool isActive;

    Animator animatorWalking;

    // for steering calculation
    public float mass = 15;
    public float maxVelocity = 2;
    public float maxForce = 5;
    private Vector3 velocity;

    // for particles
    [SerializeField] private ParticleSystem heartsParticles;

    // function to be called from game controller
    public void StartCustomer(Transform start, Transform waiting, Transform end, System.Action onArrived, System.Action onCake, System.Action onFinished, bool alreadyWaiting)
    {
        startPoint = start;
        waitingPoint = waiting;
        endPoint = end;

        onCustomerArrived = onArrived;
        onReceivingCake = onCake;
        onCustomerFinished = onFinished;

        // for garden persistance
        transform.position = alreadyWaiting ? waitingPoint.position : startPoint.position;
        state = alreadyWaiting ? CustomerStates.Waiting : CustomerStates.Arriving;
        isActive = true;

        animatorWalking = GetComponentInChildren<Animator>();
        UIManager = FindFirstObjectByType<UIManager>();
        player = PlayerController.Instance.GetComponent<PlayerPickUpDrop>();

        heartsParticles = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isActive)
        {
            return;
        }
        if (state == CustomerStates.Arriving)
        {
            Arriving();
        }
        if (state == CustomerStates.Waiting)
        {
            Waiting();
        }
        if (state == CustomerStates.Leaving)
        {
            Leaving();            
        }
    }
    void Arriving()
    {     
        Arrive(waitingPoint);

        // used to know if it's close to getting there (waiting point)
        bool isWalking = FlatDistance(transform.position, waitingPoint.position) > 0.1f;
        animatorWalking.SetFloat("Speed", isWalking ? 1f : 0f);

        if (!isWalking)
        {
            velocity = Vector3.zero;
            state = CustomerStates.Waiting;

            onCustomerArrived?.Invoke();
        }

        
    }
    void Waiting()
    {
        // if the customer gets the cake on time
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (player.held != null &&
                player.held.ingredientType == IngredientsEnum.Cake &&
                FlatDistance(player.transform.position, transform.position) < minDistance)
            {
                Destroy(player.held.gameObject);
                player.held = null;

                UIManager.SetOrder("Thank you for the cake!");

                onReceivingCake?.Invoke();

                state = CustomerStates.Leaving;
            }
        }
    }
    void Leaving()
    {
        Seek(endPoint);

        bool isWalking = FlatDistance(transform.position, endPoint.position) > 0.1f;
        animatorWalking.SetFloat("Speed", isWalking ? 1f : 0f);

        if (!isWalking)
        {
            isActive = false;
            onCustomerFinished?.Invoke();
            Destroy(gameObject);
        }
    }

    public void playParticles()
    {
        heartsParticles.Play();
    }

    // THIS CODE IS NOT MINE (SEEK), it was taken from: https://gamedev.stackexchange.com/a/162336
    void Seek(Transform point)
    {       
        if(FlatDistance(transform.position, point.position) < 0.1f)
        {
            velocity = Vector3.zero;
            return;
        }

        Vector3 desiredVelocity = point.position - transform.position;
        desiredVelocity.y = 0f;
        desiredVelocity = desiredVelocity.normalized * maxVelocity;

        Vector3 steering = desiredVelocity - velocity;
        steering = Vector3.ClampMagnitude(steering, maxForce);
        steering /= mass;

        velocity = Vector3.ClampMagnitude(velocity + steering, maxVelocity);
        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.001f)
            transform.forward = velocity.normalized;

        Debug.DrawRay(transform.position, velocity.normalized * 2, Color.green);
        Debug.DrawRay(transform.position, desiredVelocity.normalized * 2, Color.magenta);
    }

    // Very similar to seek, only changed the slow down when approaching the target
    void Arrive(Transform point)
    {
        float distance = FlatDistance(transform.position, point.position);

        if (distance < 0.1f)
        {
            velocity = Vector3.zero;
            return;
        }

        Vector3 desiredVelocity = point.position - transform.position;
        desiredVelocity.y = 0f;

        // Slow down when approaching the target
        float speed = maxVelocity * (distance / 2f);
        speed = Mathf.Min(speed, maxVelocity);

        desiredVelocity = desiredVelocity.normalized * speed;

        Vector3 steering = desiredVelocity - velocity;
        steering = Vector3.ClampMagnitude(steering, maxForce);
        steering /= mass;

        velocity = Vector3.ClampMagnitude(velocity + steering, maxVelocity);
        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.001f)
            transform.forward = velocity.normalized;

        Debug.DrawRay(transform.position, velocity.normalized * 2, Color.green);
        Debug.DrawRay(transform.position, desiredVelocity.normalized * 2, Color.magenta);
    }
    // for problems with height distance
    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
