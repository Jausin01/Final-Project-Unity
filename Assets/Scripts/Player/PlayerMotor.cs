using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;

    [Header("Ground")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundMask;

    [SerializeField] private CombatManager combatManager;

    private CharacterController controller;
    private PlayerInput input;

    private Vector2 moveInput;
    private bool sprintHeld;
    private bool jumpRequested;

    private Vector3 velocity;
    private bool canMove = true;
    private bool isGrounded;
    public bool IsSprinting() => sprintHeld;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = new PlayerInput();
    }

    void OnEnable()
    {
        input.Enable();

        input.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        input.Player.Sprint.performed += ctx => sprintHeld = true;
        input.Player.Sprint.canceled += ctx => sprintHeld = false;

        input.Player.Jump.performed += ctx => jumpRequested = true;
    }

    void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        if (!canMove) return;

        HandleMovement();
        HandleGravity();

        //Debug.Log($"Grounded: {isGrounded} | Y Velocity: {velocity.y}");
    }

    void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (!isGrounded)
            jumpRequested = false;

        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        HandleJump();

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        bool canSprint = player.CanSprint && player.HasStamina;

        bool isSprinting = sprintHeld && canSprint;

        float speed = isSprinting ? runSpeed : walkSpeed;

        controller.Move(move * speed * Time.deltaTime);

    }

    void HandleGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleJump()
    {
        if (jumpRequested && isGrounded)
        {
            if (!player.HasStamina)
                return;

            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpRequested = false;
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;
    }
}
