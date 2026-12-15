using UnityEngine;

public class CollectibleScript : MonoBehaviour
{
    // Calavera = -0.2 (distopia), Cristall = +0.2 (utopia)
    public float stateChange = -0.2f;

    [Header("Flotar")]
    public float floatHeight = 0.25f;    // quant puja i baixa
    public float floatSpeed = 2f;        // velocitat de pujar i baixar

    [Header("Rotar")]
    public float rotationSpeed = 60f;    // graus per segon

    Vector3 startPosition;
    float offset;

    void Start()
    {
        // Guardar la posició inicial
        startPosition = transform.position;

        // Desfasament aleatori perquè no flotin tots alhora
        offset = Random.Range(0f, 2f * Mathf.PI);
    }

    void Update()
    {
        // Pujar i baixar suaument
        float y = Mathf.Sin(Time.time * floatSpeed + offset) * floatHeight;
        transform.position = startPosition + Vector3.up * y;

        // Girar sobre l'eix vertical
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    // Quan el Player entra al trigger
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Enviar el modificador al WorldManager
            WorldManagerScript.Instance.ModifyState(stateChange);

            // Eliminar l'objecte recollit
            Destroy(gameObject);
        }
    }
}