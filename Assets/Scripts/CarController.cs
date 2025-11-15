using UnityEngine;

public class CarController : MonoBehaviour
{
    public float motorForce = 1500f;
    public float steerForce = 50f;
    public float brakeForce = 3000f;

    private Rigidbody rb;
    private bool isPlayerDriving = false;
    private float verticalInput;
    private float horizontalInput;
    private bool braking;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isPlayerDriving)
        {
            verticalInput = Input.GetAxis("Vertical");
            horizontalInput = Input.GetAxis("Horizontal");
            braking = Input.GetKey(KeyCode.Space);
        }
    }

    void FixedUpdate()
    {
        if (isPlayerDriving)
        {
            float motor = verticalInput * motorForce;
            float steering = horizontalInput * steerForce;

            rb.AddForce(transform.forward * motor);
            rb.AddTorque(transform.up * steering);

            if (braking)
            {
                rb.AddForce(-rb.velocity.normalized * brakeForce);
            }
        }
    }

    public void SetPlayerDriving(bool driving)
    {
        isPlayerDriving = driving;
    }
}
