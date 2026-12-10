using UnityEngine;

public class WorldObjectScript : MonoBehaviour
{
    // Nivell en el que canvia aquest objecte (1 a 5)
    [Range(1, 5)]
    public int level = 1;

    // Materials de cada estat (mateix ordre que els slots del Mesh Renderer)
    public Material[] neutralMaterials;
    public Material[] utopicMaterials;
    public Material[] dystopicMaterials;

    // Prefabs de partícules (des de la carpeta Assets/Particles)
    public ParticleSystem utopicParticlesPrefab;
    public ParticleSystem dystopicParticlesPrefab;

    // Mida en cada estat (1 = mida original, 1.5 = més gran, 0.6 = més petit)
    public float utopicScale = 1f;
    public float dystopicScale = 1f;

    Renderer objectRenderer;
    ParticleSystem utopicParticles;
    ParticleSystem dystopicParticles;
    Vector3 originalScale;

    void Start()
    {
        // Agafar el Renderer i guardar la mida original
        objectRenderer = GetComponentInChildren<Renderer>();
        originalScale = transform.localScale;

        // Punt just a dalt de l'objecte (centre en X/Z, part més alta en Y)
        Bounds bounds = objectRenderer.bounds;
        Vector3 topPosition = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);

        // Crear les partícules com a fills, a dalt de l'objecte
        utopicParticles = Instantiate(utopicParticlesPrefab, topPosition, Quaternion.identity, transform);
        dystopicParticles = Instantiate(dystopicParticlesPrefab, topPosition, Quaternion.identity, transform);

        // Aplicar l'estat inicial
        UpdateState(0f);

        // Escoltar l'event del WorldManager
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateState);
    }

    // Decidir l'estat i canviar materials, partícules i mida
    void UpdateState(float worldState)
    {
        float threshold = level * 0.2f - 0.01f;

        // Apagar les dues partícules i després encendre la que toqui
        utopicParticles.Stop();
        dystopicParticles.Stop();

        if (worldState <= -threshold)
        {
            objectRenderer.materials = dystopicMaterials;
            dystopicParticles.Play();
            transform.localScale = originalScale * dystopicScale;
        }
        else if (worldState >= threshold)
        {
            objectRenderer.materials = utopicMaterials;
            utopicParticles.Play();
            transform.localScale = originalScale * utopicScale;
        }
        else
        {
            objectRenderer.materials = neutralMaterials;
            transform.localScale = originalScale;
        }
    }
}