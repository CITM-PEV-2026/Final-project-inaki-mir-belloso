using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerScript : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 6f;
    public float rotationSpeed = 15f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    CharacterController controller;
    Animator animator;
    Transform cameraTransform;
    InputSystem_Actions inputActions;

    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        cameraTransform = Camera.main.transform;

        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Disable();
    }

    void Update()
    {
        // Llegir tecles WASD i shift
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();
        bool sprint = inputActions.Player.Sprint.IsPressed();

        // Eixos de la càmara en horitzontal
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // El personatge mira sempre on apunta el mouse
        Quaternion targetRotation = Quaternion.LookRotation(forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // Direcció de moviment
        Vector3 direction = (forward * input.y + right * input.x).normalized;
        
        float speed = 0;
        
        // 0 = idle 0.5 = walk 1 = run
        float animSpeed = 0;   

        if (direction != Vector3.zero)
        {
            if (sprint)
            {
                speed = runSpeed;
                animSpeed = 1f;
            }
            else
            {
                speed = walkSpeed;
                animSpeed = 0.5f;
            }
        }

        // Gravetat i saltar si està al terra
        if (controller.isGrounded)
        {
            verticalVelocity = -2f;

            if (inputActions.Player.Jump.WasPressedThisFrame())
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                animator.SetTrigger("Jump");
            }
        }
        verticalVelocity += gravity * Time.deltaTime;

        // Aplicar el moviment al CharacterController
        Vector3 move = direction * speed;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Enviar la velocitat a l'animator
        animator.SetFloat("Speed", animSpeed, 0.1f, Time.deltaTime);
    }
}