using UnityEngine;

public class CollectibleScript : MonoBehaviour
{
    // Calavera = -0.2 (distopia)
    // Cristal = +0.2 (utopia)
    public float stateChange = -0.2f;

    // Cuando el jugador colisiona amb un objecte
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