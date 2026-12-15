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

    // Canvi de model en l'estat distòpic (opcional, deixar buit si no en té)
    public GameObject normalModel;
    public GameObject dystopicModel;

    // Prefabs de partícules (des de la carpeta Assets/Particles)
    public ParticleSystem utopicParticlesPrefab;
    public ParticleSystem dystopicParticlesPrefab;

    // Mida en cada estat (1 = mida original) i velocitat del canvi
    public float utopicScale = 1f;
    public float dystopicScale = 1f;
    public float scaleSpeed = 3f;

    Renderer objectRenderer;
    ParticleSystem utopicParticles;
    ParticleSystem dystopicParticles;
    Vector3 originalScale;
    Vector3 targetScale;

    void Start()
    {
        // Agafar el Renderer i guardar la mida original
        objectRenderer = GetComponentInChildren<Renderer>();
        originalScale = transform.localScale;
        targetScale = originalScale;

        // Punt just a dalt de l'objecte
        Bounds bounds = objectRenderer.bounds;
        Vector3 topPosition = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);

        // Crear les partícules com a fills, a dalt de l'objecte
        utopicParticles = Instantiate(utopicParticlesPrefab, topPosition, Quaternion.identity, transform);
        dystopicParticles = Instantiate(dystopicParticlesPrefab, topPosition, Quaternion.identity, transform);

        // Aplicar l'estat inicial i escoltar l'event
        UpdateState(0f);
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateState);
    }

    void Update()
    {
        // Canviar de mida a poc a poc cap a la mida objectiu
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);
    }

    // Decidir l'estat i canviar materials, model, partícules i mida
    void UpdateState(float worldState)
    {
        float threshold = level * 0.2f - 0.01f;

        utopicParticles.Stop();
        dystopicParticles.Stop();

        if (worldState <= -threshold)
        {
            objectRenderer.materials = dystopicMaterials;
            ShowDystopicModel(true);
            dystopicParticles.Play();
            targetScale = originalScale * dystopicScale;
        }
        else if (worldState >= threshold)
        {
            objectRenderer.materials = utopicMaterials;
            ShowDystopicModel(false);
            utopicParticles.Play();
            targetScale = originalScale * utopicScale;
        }
        else
        {
            objectRenderer.materials = neutralMaterials;
            ShowDystopicModel(false);
            targetScale = originalScale;
        }
    }

    // Activar un model o l'altre (només si l'objecte té model distòpic)
    void ShowDystopicModel(bool show)
    {
        if (dystopicModel == null) return;

        normalModel.SetActive(!show);
        dystopicModel.SetActive(show);
    }
}