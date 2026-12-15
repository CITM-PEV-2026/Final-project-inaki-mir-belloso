using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LowPolyWaterScript : MonoBehaviour
{
    [Header("Mida")]
    public float size = 200f;        // mida total de l'oceà (metres)
    public int resolution = 60;      // quadrats per costat (més = triangles més petits)

    [Header("Onades")]
    public float waveHeight = 0.3f;
    public float waveLength = 6f;
    public float waveSpeed = 1f;

    Mesh mesh;
    Vector3[] baseVertices;
    Vector3[] vertices;

    // Crear la malla de l'aigua
    void Start()
    {
        int quads = resolution * resolution;
        vertices = new Vector3[quads * 6];
        int[] triangles = new int[quads * 6];

        float step = size / resolution;
        float half = size / 2f;
        int i = 0;

        // Cada quadrat són 2 triangles amb vèrtexs propis (així es veu facetat, low poly)
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                Vector3 a = new Vector3(x * step - half, 0f, z * step - half);
                Vector3 b = a + new Vector3(step, 0f, 0f);
                Vector3 c = a + new Vector3(0f, 0f, step);
                Vector3 d = a + new Vector3(step, 0f, step);

                vertices[i] = a; vertices[i + 1] = c; vertices[i + 2] = b;
                vertices[i + 3] = b; vertices[i + 4] = c; vertices[i + 5] = d;

                for (int t = 0; t < 6; t++)
                    triangles[i + t] = i + t;

                i += 6;
            }
        }

        baseVertices = (Vector3[])vertices.Clone();

        mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }

    // Moure els vèrtexs per fer onades
    void Update()
    {
        float time = Time.time * waveSpeed;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 p = baseVertices[i];

            // Dues ones creuades perquè no sigui un patró repetitiu
            float wave1 = Mathf.Sin(p.x / waveLength + time);
            float wave2 = Mathf.Cos(p.z / waveLength * 0.8f + time * 0.7f);

            p.y = (wave1 + wave2) * 0.5f * waveHeight;
            vertices[i] = p;
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();   // recalcular la llum de cada cara (efecte facetat)
        mesh.RecalculateBounds();
    }
}