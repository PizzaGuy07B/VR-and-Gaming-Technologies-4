using StarterAssets;
using UnityEngine;
using UnityEngine.Audio;
public class RagdollController : MonoBehaviour
{
    public Animator animator;

    private CharacterController characterController;

    public ThirdPersonController thirdPersonController;
    public Rigidbody[] ragdollBodies;
    public Collider[] ragdollColliders;
    public AudioSource audioSource;
    public AudioClip ragdollSound;

    private bool isRagdoll = false;

    void Start()
    {
        characterController = gameObject.GetComponent<CharacterController>();
        SetRagdoll(false);
    }

    void Update()
    {
        
    }

    public void OnRagdoll()
    {
        animator.SetTrigger("R key");
        ActivateRagdoll();
        print("Ragdoll ON!");
    }

    public void ActivateRagdoll()
    {
        if (isRagdoll == false)
        {
            isRagdoll = true;

            animator.enabled = false;

            SetRagdoll(true);

            if (audioSource != null && ragdollSound != null)
            {
                audioSource.PlayOneShot(ragdollSound);
            }
        }
        else
        {
            isRagdoll = false;

            animator.enabled = true;

            SetRagdoll(false);
        }

        
    }

    void SetRagdoll(bool enabled)
    {
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !enabled;

            if(enabled)
            {
                rb.linearVelocity = characterController.velocity;
            }
        }

        foreach (Collider col in ragdollColliders)
        {
            col.enabled = enabled;
        }

        thirdPersonController.enabled = !enabled;

        animator.enabled = !enabled;

        characterController.enabled = !enabled;

        if (audioSource != null && ragdollSound != null)
        {
            audioSource.PlayOneShot(ragdollSound);
        }
    }
}

