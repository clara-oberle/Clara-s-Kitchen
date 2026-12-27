using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody rb;

    public float Speed;
    public Transform Camera;

    // for walking animations
    Animator animatorWalking;

    // to prevent duplicate players
    public static PlayerController Instance { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animatorWalking = GetComponentInChildren<Animator>();
    }
    private void Awake()
    {
        // to prevent duplicates
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // For applying forces, modifying velocities, and physics calculations.
    void FixedUpdate()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        float Vertical = Input.GetAxis("Vertical");

        // Camera right = x axis, camera forward = z axis
        Vector3 Movement = Camera.right * Horizontal + Camera.forward * Vertical;
        Movement.y = 0f;
        
        // To ensure that the player doesn't move diagonally faster than straight
        Movement = Movement.normalized;

        rb.linearVelocity = new Vector3(Movement.x * Speed, rb.linearVelocity.y, Movement.z * Speed);
        
        // for walking animation
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        animatorWalking.SetFloat("Speed", velocity.magnitude);
       
        // For character rotation
        if (Movement.magnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(Movement);

            // Interpolates between rb.rotation and targetRotation
            rb.MoveRotation(Quaternion.Lerp(rb.rotation, targetRotation, 10f * Time.fixedDeltaTime));
        }
    }
}


