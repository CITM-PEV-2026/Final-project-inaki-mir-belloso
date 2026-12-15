using UnityEngine;

public class SkyboxScript : MonoBehaviour
{
    [Header("Skyboxes")]
    public Material neutralSkybox;
    public Material utopicSkybox;
    public Material dystopicSkybox;

    [Header("Partícules d'ambient (opcional)")]
    public ParticleSystem utopicAmbientPrefab;
    public ParticleSystem dystopicAmbientPrefab;

    ParticleSystem utopicAmbient;
    ParticleSystem dystopicAmbient;

    void Start()
    {
        // Crear les partícules d'ambient com a fills del Player (el segueixen)
        Transform player = GameObject.FindWithTag("Player").transform;
        utopicAmbient = CreateAmbient(utopicAmbientPrefab, player);
        dystopicAmbient = CreateAmbient(dystopicAmbientPrefab, player);

        // Estat inicial i escoltar l'event
        UpdateWorld(0f);
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateWorld);
    }

    // Canviar skybox i partícules d'ambient només al nivell màxim (-1 o +1)
    void UpdateWorld(float worldState)
    {
        bool maxDystopic = worldState <= -0.99f;
        bool maxUtopic = worldState >= 0.99f;

        if (maxDystopic)
            RenderSettings.skybox = dystopicSkybox;
        else if (maxUtopic)
            RenderSettings.skybox = utopicSkybox;
        else
            RenderSettings.skybox = neutralSkybox;
        
        SetAmbient(utopicAmbient, maxUtopic);
        SetAmbient(dystopicAmbient, maxDystopic);
    }

    // Crear unes partícules d'ambient centrades al Player (si n'hi ha)
    ParticleSystem CreateAmbient(ParticleSystem prefab, Transform parent)
    {
        if (prefab == null) return null;

        ParticleSystem ambient = Instantiate(prefab, parent);
        ambient.transform.localPosition = Vector3.zero;
        ambient.transform.localRotation = Quaternion.identity;
        return ambient;
    }

    // Encendre o apagar unes partícules d'ambient (si n'hi ha)
    void SetAmbient(ParticleSystem ambient, bool active)
    {
        if (ambient == null) return;

        if (active) ambient.Play();
        else ambient.Stop();
    }
}