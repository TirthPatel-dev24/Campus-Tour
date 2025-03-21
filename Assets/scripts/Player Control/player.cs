using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 2f;
    public CharacterController characterController;
    public float gravity = -9.81f;
    public float jumpHeight = 1f;
    public float crouchSpeed = 2.5f;
    public float crouchHeight = 0.5f;
    public float standHeight = 2f;
    public bool isCrouching = false;
    private Vector3 velocity;
    private bool isGrounded;

    void Update()
    {
        isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        HandleCameraMovement();
        HandlePlayerMovement();

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            HandleJump();
        }

        
    }
    void Start()
    {
        
    }
    void HandleCameraMovement()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        float verticalLookRotation = Camera.main.transform.localEulerAngles.x - mouseY;
        Camera.main.transform.localRotation = Quaternion.Euler(verticalLookRotation, 0, 0);
    }

    void HandlePlayerMovement()
    {
        float currentSpeed = isCrouching ? crouchSpeed : speed;
        float moveForwardBackward = Input.GetAxis("Vertical") * currentSpeed;
        float moveLeftRight = Input.GetAxis("Horizontal") * currentSpeed;
        Vector3 move = transform.right * moveLeftRight + transform.forward * moveForwardBackward;
        characterController.Move(move * Time.deltaTime);
    }

    void HandleJump()
    {
        if (isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void HandleCrouch()
    {
        isCrouching = !isCrouching;
        characterController.height = isCrouching ? crouchHeight : standHeight;
    }
}