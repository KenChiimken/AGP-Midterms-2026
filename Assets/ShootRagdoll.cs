using Unity.VisualScripting;
using UnityEngine;

public class ShootRagdoll : MonoBehaviour
{
    private Rigidbody[] ragdollRB;
    private Collider[] ragdollColliders;
    private Animator animator;

    public Collider mainCollider;
    public float forceMultiplier = 10f;
    private bool isDead = false;

    void Awake()
    {
        ragdollRB = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();
        animator = GetComponent<Animator>();

        DisableRagdoll();
    }

    void DisableRagdoll()
    {
        foreach (Rigidbody rb in ragdollRB)
        {
            rb.isKinematic = true;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col != mainCollider)
                col.enabled = false;
        }

        if (animator != null)
            animator.enabled = true;
    }

    void EnableRagdoll(Vector3 hitDirection, Rigidbody hitBody)
    {
        isDead = true;

        if (animator != null)
            animator.enabled = false;

        if (mainCollider != null)
            mainCollider.enabled = false;

        foreach (Rigidbody rb in ragdollRB)
        {
            rb.isKinematic = false;
        }

        foreach (Collider col in ragdollColliders)
        {
            col.enabled = true;
        }

        if (hitBody != null)
            hitBody.AddForce(hitDirection * forceMultiplier, ForceMode.Impulse);
    }

    public void TakeDamage(Vector3 hitDirection, Rigidbody hitBody)
    {
        if (isDead) return;

        EnableRagdoll(hitDirection, hitBody);
    }
}
