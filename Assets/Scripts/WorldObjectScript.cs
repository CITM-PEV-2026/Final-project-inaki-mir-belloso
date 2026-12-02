using UnityEngine;

public class WorldObjectScript : MonoBehaviour
{
    public enum State { Neutral, Dystopic, Utopic }

    // Nivell en el que canvia aquest objecte (1 a 5).
    // Nivel 1 canvia con 1 calavera/cristal, nivell 5 amb 5.
    [Range(1, 5)]
    public int level = 1;

    public State currentState = State.Neutral;

    // Començar a escoltar l'event i aplicar l'estat iniciar
    void Start()
    {
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateState);
        UpdateState(WorldManagerScript.Instance.worldState);
    }

    // Deixar d'escoltar al destruir-se
    void OnDestroy()
    {
        if (WorldManagerScript.Instance != null)
            WorldManagerScript.Instance.OnWorldStateChanged.RemoveListener(UpdateState);
    }

    // Decidir l'estat segons el valor global
    void UpdateState(float worldState)
    {
        // Valor necessari per canviar aquest objecte (nivell 1 = 0.2, nivell 5 = 1)
        float threshold = level * 0.2f - 0.01f; // -0.01 evita errors de decimals

        State newState = State.Neutral;

        if (worldState <= -threshold)
            newState = State.Dystopic;
        else if (worldState >= threshold)
            newState = State.Utopic;

        // Només actuar si l'estat és diferent
        if (newState != currentState)
        {
            currentState = newState;
            Debug.Log(name + " now is " + currentState);
            
        }
    }
}