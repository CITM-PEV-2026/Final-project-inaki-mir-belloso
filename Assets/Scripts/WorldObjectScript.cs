using System.Collections;
using UnityEngine;

public class WorldObjectScript : MonoBehaviour
{
    // Nivell en el que canvia aquest objecte (1 a 5)
    [Range(1, 5)]
    public int level = 1;

    [Header("Models (opcional: buit = es queda el model normal)")]
    public GameObject utopicModelPrefab;
    public GameObject dystopicModelPrefab;
    public float swapDuration = 0.25f;           // temps que tarda a encongir-se

    [Header("Materials (opcional: llista buida = no canvia el material)")]
    public Material[] neutralMaterials;
    public Material[] utopicMaterials;
    public Material[] dystopicMaterials;

    [Header("Partícules (opcional: buit = sense partícules)")]
    public ParticleSystem utopicParticlesPrefab;
    public ParticleSystem dystopicParticlesPrefab;

    [Header("Mida (1 = mida original)")]
    public float utopicScale = 1f;
    public float dystopicScale = 1f;
    public float scaleSpeed = 3f;

    Renderer objectRenderer;
    Renderer[] normalRenderers;
    Collider[] normalColliders;
    GameObject utopicModel;
    GameObject dystopicModel;
    ParticleSystem utopicParticles;
    ParticleSystem dystopicParticles;
    Vector3 originalScale;
    Vector3 targetScale;

    int currentModel = 0;   // 0 = normal, 1 = utòpic, 2 = distòpic
    bool isSwapping;        // true mentre s'encongeix per canviar de model

    void Start()
    {
        // 1. Guardar el model normal (abans de crear res més) i la mida original
        objectRenderer = GetComponentInChildren<Renderer>();
        normalRenderers = GetComponentsInChildren<Renderer>();
        normalColliders = GetComponentsInChildren<Collider>();
        originalScale = transform.localScale;
        targetScale = originalScale;

        // 2. Crear els models alternatius (si n'hi ha)
        utopicModel = CreateModel(utopicModelPrefab);
        dystopicModel = CreateModel(dystopicModelPrefab);

        // 3. Crear les partícules a dalt de l'objecte (si n'hi ha)
        Vector3 topPosition = GetTopPosition();
        utopicParticles = CreateParticles(utopicParticlesPrefab, topPosition);
        dystopicParticles = CreateParticles(dystopicParticlesPrefab, topPosition);

        // 4. Aplicar l'estat inicial i escoltar l'event
        UpdateState(0f);

        if (WorldManagerScript.Instance != null)
            WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateState);
        else
            Debug.LogWarning(name + ": no hi ha WorldManagerScript a l'escena");
    }

    void Update()
    {
        // Canviar de mida a poc a poc (excepte mentre s'encongeix per canviar de model)
        if (!isSwapping)
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);
    }

    // Decidir l'estat i aplicar tots els canvis
    void UpdateState(float worldState)
    {
        float threshold = level * 0.2f - 0.01f;

        bool dystopic = worldState <= -threshold;
        bool utopic = worldState >= threshold;

        if (dystopic)
        {
            if (dystopicModel == null) SetMaterials(dystopicMaterials);
            targetScale = originalScale * dystopicScale;
        }
        else if (utopic)
        {
            if (utopicModel == null) SetMaterials(utopicMaterials);
            targetScale = originalScale * utopicScale;
        }
        else
        {
            SetMaterials(neutralMaterials);
            targetScale = originalScale;
        }

        // Quin model s'ha de veure ara
        int newModel = 0;
        if (utopic && utopicModel != null) newModel = 1;
        if (dystopic && dystopicModel != null) newModel = 2;

        // Si canvia el model, fer-ho amb animació
        if (newModel != currentModel)
        {
            StopAllCoroutines();
            StartCoroutine(SwapModel(newModel));
        }

        SetParticles(utopic, dystopic);
    }

    // Encongir, canviar de model i tornar a créixer
    IEnumerator SwapModel(int newModel)
    {
        isSwapping = true;

        // Encongir fins a desaparèixer
        Vector3 startScale = transform.localScale;
        float time = 0f;
        while (time < swapDuration)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, time / swapDuration);
            yield return null;
        }

        // Canviar de model mentre no es veu
        ShowModel(newModel);

        // Update el farà créixer fins a targetScale
        isSwapping = false;
    }

    // Activar el model indicat (0 normal, 1 utòpic, 2 distòpic) i amagar els altres
    void ShowModel(int model)
    {
        currentModel = model;

        if (utopicModel != null) utopicModel.SetActive(model == 1);
        if (dystopicModel != null) dystopicModel.SetActive(model == 2);

        // El model normal: renderers i col·liders només quan toca
        foreach (Renderer r in normalRenderers)
            r.enabled = model == 0;

        foreach (Collider c in normalColliders)
            c.enabled = model == 0;
    }

    // Crear un model alternatiu amb la seva mida real, com a fill i amagat
    GameObject CreateModel(GameObject prefab)
    {
        if (prefab == null) return null;

        // Crear-lo sense pare (mida real del prefab) i després fer-lo fill mantenint aquesta mida
        GameObject model = Instantiate(prefab, transform.position, transform.rotation);
        model.transform.SetParent(transform, true);

        // Treure qualsevol WorldObjectScript que porti el prefab (el controla aquest objecte)
        foreach (WorldObjectScript script in model.GetComponentsInChildren<WorldObjectScript>())
            Destroy(script);

        model.SetActive(false);
        return model;
    }

    // Crear unes partícules com a fill, a la posició indicada
    ParticleSystem CreateParticles(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return null;

        return Instantiate(prefab, position, Quaternion.identity, transform);
    }

    // Punt just a dalt del model normal (o la posició de l'objecte si no té model)
    Vector3 GetTopPosition()
    {
        if (objectRenderer == null) return transform.position;

        Bounds bounds = objectRenderer.bounds;
        return new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
    }

    // Canviar els materials del model normal (si hi ha llista i Renderer)
    void SetMaterials(Material[] materials)
    {
        if (objectRenderer == null || materials == null || materials.Length == 0) return;

        objectRenderer.materials = materials;
    }

    // Encendre o apagar les partícules (si n'hi ha)
    void SetParticles(bool utopic, bool dystopic)
    {
        if (utopicParticles != null)
        {
            if (utopic) utopicParticles.Play();
            else utopicParticles.Stop();
        }

        if (dystopicParticles != null)
        {
            if (dystopic) dystopicParticles.Play();
            else dystopicParticles.Stop();
        }
    }
}