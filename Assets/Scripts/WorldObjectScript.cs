using UnityEngine;

public class WorldObjectScript : MonoBehaviour
{
    public enum State { Neutral, Dystopic, Utopic }

    // Nivell en el que canvia aquest objecte (1 a 5).
    [Range(1, 5)]
    public int level = 1;

    public State currentState = State.Neutral;

    // Materials de cada estat (mateix ordre que els slots del Mesh Renderer)
    public Material[] neutralMaterials;
    public Material[] utopicMaterials;
    public Material[] dystopicMaterials;

    Renderer objectRenderer;

    // Agafar el Renderer, escoltar l'event i posar els materials inicials
    void Start()
    {
        objectRenderer = GetComponent<Renderer>();

        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateState);
        objectRenderer.materials = neutralMaterials;
    }

    // Deixar d'escoltar al destruir-se
    void OnDestroy()
    {
        if (WorldManagerScript.Instance != null)
            WorldManagerScript.Instance.OnWorldStateChanged.RemoveListener(UpdateState);
    }

    // Decidir l'estat i canviar els materials
    void UpdateState(float worldState)
    {
        float threshold = level * 0.2f - 0.01f;

        if (worldState <= -threshold)
        {
            currentState = State.Dystopic;
            objectRenderer.materials = dystopicMaterials;
        }
        else if (worldState >= threshold)
        {
            currentState = State.Utopic;
            objectRenderer.materials = utopicMaterials;
        }
        else
        {
            currentState = State.Neutral;
            objectRenderer.materials = neutralMaterials;
        }
    }
}