using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerScript : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 6f;
    public float rotationSpeed = 10f;
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    CharacterController controller;
    Animator animator;
    Transform cameraTransform;
    InputSystem_Actions inputActions;

    float verticalVelocity;

    // Buscar components i crear l'input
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
        // Llegir input
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();
        bool sprint = inputActions.Player.Sprint.IsPressed();

        // Eixos de la càmera en horitzontal
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        // Direcció de moviment relativa a la càmera
        Vector3 direction = (forward * input.y + right * input.x).normalized;

        // Velocitat, valor d'animació i rotació
        float speed = 0;
        float animSpeed = 0;   // 0 = idle, 0.5 = walk, 1 = run

        if (direction != Vector3.zero)
        {
            speed = sprint ? runSpeed : walkSpeed;
            animSpeed = sprint ? 1f : 0.5f;

            // Girar suaument cap a on camina (estil GTA)
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Gravetat i salt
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

        // Moure
        Vector3 move = direction * speed;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Animació de locomoció
        animator.SetFloat("Speed", animSpeed, 0.1f, Time.deltaTime);
    }
}