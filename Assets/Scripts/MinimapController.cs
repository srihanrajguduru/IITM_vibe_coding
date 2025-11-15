using UnityEngine;

public class MinimapController : MonoBehaviour
{
    public Transform player;
    private Camera minimapCamera;

    void Start()
    {
        minimapCamera = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 newPosition = player.position;
            newPosition.y = transform.position.y;
            transform.position = newPosition;
            transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
        }
    }
}
