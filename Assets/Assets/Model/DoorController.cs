using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator animator;
    private AudioSource doorSound;  // Audio source for door sound
    private bool isOpen = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        doorSound = GetComponent<AudioSource>();  // Get AudioSource

        if (doorSound == null)
        {
            Debug.LogError("No AudioSource found for door sound on " + gameObject.name);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("PlayerNear", true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("PlayerNear", false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && animator.GetBool("PlayerNear"))  // Press 'E' to interact
        {
            isOpen = !isOpen;
            animator.SetBool("isOpen", isOpen);

            if (doorSound != null)
            {
                doorSound.Play();
            }
        }
    }
}
