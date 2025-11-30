using UnityEngine;
using UnityEngine.InputSystem;

public class MotionObjectController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    [Header("References")]
    public Transform cameraTransform;
    public Transform playerTransform;

    // Input Actions
    public InputAction movementAction;
    public InputAction jumpAction;

    private Vector3 moveDirection;
    private Vector3 velocity;
    private CharacterController controller;
    private bool isGrounded;

    void OnEnable()
    {
        movementAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        movementAction.Disable();
        jumpAction.Disable();
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
            Debug.LogError("CharacterController component is missing!");
    }

    void Update()
    {
        // Check ground
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        // Rotate player to follow camera yaw
        float cameraY = cameraTransform.eulerAngles.y;
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, cameraY, 0),
            0.1f
        );

        // Read input from Input System
        Vector2 input = movementAction.ReadValue<Vector2>();

        float x = input.x;
        float z = input.y;

        // Convert input to world movement
        moveDirection = transform.right * x + transform.forward * z;

        controller.Move(moveDirection * moveSpeed * Time.deltaTime);

        // Jump
        if (jumpAction.triggered && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Sync VR player object
        if (playerTransform != null)
        {
            playerTransform.position = transform.position;
        }
    }
}