using UnityEngine;

public class SkyboxScript : MonoBehaviour
{
    // Skyboxes de cada estat (arrossegar des del Project)
    public Material neutralSkybox;
    public Material utopicSkybox;
    public Material dystopicSkybox;

    void Start()
    {
        // Posar el skybox neutral a l'inici i escoltar l'event
        RenderSettings.skybox = neutralSkybox;
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateSkybox);
    }

    // Canviar el skybox només al nivell màxim (-1 o +1)
    void UpdateSkybox(float worldState)
    {
        if (worldState <= -0.99f)
            RenderSettings.skybox = dystopicSkybox;
        else if (worldState >= 0.99f)
            RenderSettings.skybox = utopicSkybox;
        else
            RenderSettings.skybox = neutralSkybox;

        // Actualitzar la il·luminació ambiental segons el nou skybox
        DynamicGI.UpdateEnvironment();
    }
}