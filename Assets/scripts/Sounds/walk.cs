using UnityEngine;

public class Walk : MonoBehaviour
{
    private AudioSource footstepsSound;
    private CharacterController characterController;

    void Start()
    {
        // Get Footstep Audio Source
        footstepsSound = GetComponent<AudioSource>();

        if (footstepsSound == null)
        {
            Debug.LogError("No AudioSource found for footsteps on " + gameObject.name);
            return;
        }

        // Get CharacterController (if using CharacterController for movement)
        characterController = GetComponent<CharacterController>();

        if (characterController == null)
        {
            Debug.LogError("No CharacterController found on " + gameObject.name);
            return;
        }

        // Ensure footsteps sound does not loop (Play manually in Update)
        footstepsSound.loop = true;
    }

    void Update()
    {
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);
        bool isGrounded = characterController.isGrounded;

        if (isMoving && isGrounded)
        {
            if (!footstepsSound.isPlaying)
            {
                footstepsSound.Play();
            }
        }
        else
        {
            footstepsSound.Pause();
        }
    }
}
