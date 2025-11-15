using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public float damage = 10f;
    public float range = 100f;
    public float fireRate = 15f;
    public Camera mainCamera;

    private float nextTimeToFire = 0f;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, range))
        {
            Debug.Log("Hit: " + hit.transform.name);

            // Example of how to apply damage to an object with a health script
            // This assumes the target object has a script with a 'TakeDamage' method.
            // For example, if you want to shoot other NPCs, they would need a script like 'NpcStats'.
            /*
            NpcStats target = hit.transform.GetComponent<NpcStats>();
            if (target != null)
            {
                target.TakeDamage((int)damage);
            }
            */
        }
    }
}
