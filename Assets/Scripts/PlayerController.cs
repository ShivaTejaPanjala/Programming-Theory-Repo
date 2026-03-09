using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float[] gearSpeeds = {0f, 12f, 18f, 24f, 30f, 36f};
    public float reverseSpeed = -10f;

    public float acceleration = 6f;
    public float laneChangeSpeed = 10f;

    public float steerAngle = 25f;
    public float steerSmooth = 8f;

    private Rigidbody rb;

    private int currentGear = 1;
    private float currentSpeed;

    private int currentLane = 1;
    private float[] lanePositions = { -6f, 2f, 10f };

    private float targetX;
    private float currentSteer;

    private bool crashed = false;

    public GameUIHandler ui;

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        startPosition = transform.position;
        startRotation = transform.rotation;

        targetX = lanePositions[currentLane];
    }

    void Update()
    {
        if (crashed) return;

        HandleGearInput();
        HandleLaneInput();
        HandleSteering();
    }

    void FixedUpdate()
    {
        if (crashed) return;

        ApplyMovement();
    }

    void HandleGearInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (currentGear < gearSpeeds.Length - 1)
                currentGear++;
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            if (currentGear > 0)
                currentGear--;
        }

        if (currentGear > 0)
            currentSpeed = Mathf.Lerp(currentSpeed, gearSpeeds[currentGear], Time.deltaTime * acceleration);
        else
            currentSpeed = Mathf.Lerp(currentSpeed, reverseSpeed, Time.deltaTime * acceleration);
    }

    void HandleLaneInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            currentLane = Mathf.Max(0, currentLane - 1);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            currentLane = Mathf.Min(2, currentLane + 1);

        targetX = lanePositions[currentLane];
    }

    void HandleSteering()
    {
        float targetSteer = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            targetSteer = -steerAngle;

        if (Input.GetKey(KeyCode.RightArrow))
            targetSteer = steerAngle;

        currentSteer = Mathf.Lerp(currentSteer, targetSteer, Time.deltaTime * steerSmooth);
    }

    void ApplyMovement()
    {
        Vector3 velocity = transform.forward * currentSpeed;

        rb.linearVelocity = new Vector3(
            velocity.x,
            rb.linearVelocity.y,
            velocity.z
        );

        float newX = Mathf.Lerp(
            rb.position.x,
            targetX,
            Time.fixedDeltaTime * laneChangeSpeed
        );

        Vector3 newPosition = new Vector3(
            newX,
            rb.position.y,
            rb.position.z
        );

        rb.MovePosition(newPosition);

        Quaternion targetRot = Quaternion.Euler(0f, currentSteer, 0f);

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRot,
                Time.fixedDeltaTime * steerSmooth
            )
        );
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            crashed = true;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (ui != null)
                ui.PlayerHit();
        }
    }

    public void ResumeDriving()
    {
        crashed = false;

        transform.position = startPosition;
        transform.rotation = startRotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        currentSpeed = 0f;
        currentGear = 1;

        currentLane = 1;
        targetX = lanePositions[currentLane];
    }
}