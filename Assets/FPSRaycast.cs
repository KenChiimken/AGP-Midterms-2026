using UnityEngine;
using static UnityEngine.UI.Image;

public class FPSRaycast : MonoBehaviour
{
    public float range = 100f;
    public float fireRate = 0.4f;
    public float impactForce = 1f;

    public Camera fpsCamera;

    private float nextTimeToFire = 0f;

    public LayerMask shootableLayers;

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (fpsCamera == null)
        {
            Debug.LogWarning("FPSRaycast has no camera assigned.");
            return;
        }

        RaycastHit hit;

        if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, shootableLayers))
        {
            ShootRagdoll ragdoll = hit.collider.GetComponent<ShootRagdoll>();
            if (ragdoll != null)
            {
                ragdoll.TakeDamage(fpsCamera.transform.forward, hit.rigidbody);
            }
            else if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce, ForceMode.Impulse);
            }
        }
    }
}
