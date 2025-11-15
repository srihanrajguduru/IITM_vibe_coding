using UnityEngine;

public class CarInteraction : MonoBehaviour
{
    public float interactionDistance = 3f;
    public GameObject playerModel;

    private Camera playerCamera;
    private CarController currentCar;
    private bool inCar = false;

    void Start()
    {
        playerCamera = Camera.main;
        if (playerModel == null)
        {
            Debug.LogError("Player model is not assigned in the CarInteraction script!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (inCar)
            {
                ExitCar();
            }
            else
            {
                TryEnterCar();
            }
        }
    }

    void TryEnterCar()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactionDistance))
        {
            if (hit.collider.CompareTag("Car"))
            {
                CarController car = hit.collider.GetComponent<CarController>();
                if (car != null)
                {
                    EnterCar(car);
                }
            }
        }
    }

    void EnterCar(CarController car)
    {
        currentCar = car;
        inCar = true;

        GetComponent<PlayerController>().enabled = false;
        if (playerModel != null)
        {
            playerModel.SetActive(false);
        }

        currentCar.SetPlayerDriving(true);
        playerCamera.GetComponent<CameraController>().target = currentCar.transform;
    }

    void ExitCar()
    {
        transform.position = currentCar.transform.position + currentCar.transform.right * 2;

        GetComponent<PlayerController>().enabled = true;
        if (playerModel != null)
        {
            playerModel.SetActive(true);
        }

        currentCar.SetPlayerDriving(false);
        playerCamera.GetComponent<CameraController>().target = transform;

        currentCar = null;
        inCar = false;
    }
}
