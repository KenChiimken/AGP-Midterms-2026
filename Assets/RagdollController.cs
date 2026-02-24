using UnityEngine;

public class RagdollController : MonoBehaviour
{
    public Rigidbody[] ragdollRB;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Rigidbody rb in ragdollRB)
            rb.isKinematic = true;
    }

    public void EnableRagdoll(Vector3 hitForce, Vector3 hitPoint)
    {
        animator.enabled = false;

        foreach (Rigidbody rb in ragdollRB)
        {
            rb.isKinematic = false;
            rb.AddForceAtPosition(hitForce, hitPoint, ForceMode.Impulse);
        }
        
    }
}
