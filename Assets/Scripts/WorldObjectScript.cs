using System.Collections.Generic;
using UnityEngine;

public class WorldObjectScript : MonoBehaviour
{
    public enum State { Neutral, Dystopic, Utopic }

    // Nivell en el que canvia aquest objecte (1 a 5).
    // Nivell 1 canvia amb 1 calavera/cristall, nivell 5 amb 5.
    [Range(1, 5)]
    public int level = 1;

    public State currentState = State.Neutral;

    // Colors dels estats (el neutral és el color original de cada objecte)
    public Color dystopicColor = new Color(0.45f, 0.1f, 0.6f);  // morat
    public Color utopicColor = new Color(0.53f, 0.81f, 0.98f);  // blau cel

    // Materials de l'objecte i els seus colors originals
    Material[] materials;
    Color[] originalColors;

    // Guardar els colors originals, començar a escoltar l'event i aplicar l'estat inicial
    void Start()
    {
        List<Material> materialList = new List<Material>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            materialList.AddRange(r.materials);

        materials = materialList.ToArray();
        originalColors = new Color[materials.Length];

        for (int i = 0; i < materials.Length; i++)
            originalColors[i] = materials[i].color;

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
            ApplyColor();
        }
    }

    // Pintar tots els materials segons l'estat
    void ApplyColor()
    {
        for (int i = 0; i < materials.Length; i++)
        {
            if (currentState == State.Dystopic)
                materials[i].color = dystopicColor;
            else if (currentState == State.Utopic)
                materials[i].color = utopicColor;
            else
                materials[i].color = originalColors[i]; // tornar al color original
        }
    }
}