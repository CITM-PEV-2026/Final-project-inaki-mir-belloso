using UnityEngine;

public class ThirdPersonCameraScript : MonoBehaviour
{
    public Transform target;
    public float distance = 4f;
    public float height = 0.5f;
    public float sensitivity = 0.1f;
    public float minPitch = -30f;
    public float maxPitch = 70f;

    InputSystem_Actions inputActions;
    float yaw;
    float pitch;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
        // Bloqueja el cursor al centre
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnDisable()
    {
        inputActions.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    // LateUpdate s'executa després de que el Player s'hagi mogut
    void LateUpdate()
    {
        // Llegir el mouse y acumular el gir horitzontal i vertical
        Vector2 look = inputActions.Player.Look.ReadValue<Vector2>();

        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Colocar la càmara darrera del target orbitant segons el mouse
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 pivot = target.position + Vector3.up * height;

        transform.position = pivot - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}