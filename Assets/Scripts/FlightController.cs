using UnityEngine;

public class FlightController : MonoBehaviour
{
    [SerializeField] private float pitchSpeed = 45f;
    [SerializeField] private float yawSpeed = 45f;
    [SerializeField] private float rollSpeed = 45f;
    [SerializeField] private float thrustSpeed = 35f;
    [SerializeField] private float gravityStrength = 9.81f;

    [SerializeField] private LandingGearController gearController;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        
        // interpolate ile shaking effecti gitmesi sağlar 
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (gearController == null) gearController = GetComponent<LandingGearController>();
    }

    void Update()
    {
        if (gearController != null && !gearController.isGearDeployed)
        {
            HandleRotation();
            HandleThrust();
        }
    }

    void FixedUpdate()
    {
        bool isThrusting = Input.GetKey(KeyCode.Space);
        bool gearsOpen = gearController != null && gearController.isGearDeployed;

        if (!isThrusting || gearsOpen)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.down * gravityStrength, Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.fixedDeltaTime);
        }
    }

    private void HandleRotation()
    {
        float pitchInput = Input.GetAxis("Vertical");
        transform.Rotate(Vector3.right * pitchInput * pitchSpeed * Time.deltaTime);

        float yawInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * yawInput * yawSpeed * Time.deltaTime);

        float rollInput = 0f;
        if (Input.GetKey(KeyCode.Q)) rollInput = 1f;
        else if (Input.GetKey(KeyCode.E)) rollInput = -1f;
        transform.Rotate(Vector3.forward * rollInput * rollSpeed * Time.deltaTime);
    }

    private void HandleThrust()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            transform.position += transform.forward * thrustSpeed * Time.deltaTime;
        }
    }
}