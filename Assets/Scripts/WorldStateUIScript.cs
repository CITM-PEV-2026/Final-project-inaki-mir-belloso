using UnityEngine;
using TMPro;

public class WorldStateUIScript : MonoBehaviour
{
    public RectTransform marker;
    public TextMeshProUGUI stateLabel;

    public float moveSpeed = 5f;

    public Color dystopicColor = new Color(0.6f, 0.3f, 0.8f);
    public Color neutralColor = Color.white;
    public Color utopicColor = new Color(0.53f, 0.81f, 0.98f);

    float currentPosition;
    float targetPosition; 

    void Start()
    {
        // Escoltar l'event i mostrar l'estat inicial
        WorldManagerScript.Instance.OnWorldStateChanged.AddListener(UpdateUI);
        UpdateUI(WorldManagerScript.Instance.worldState);

        // Començar ja a la posició correcta
        currentPosition = targetPosition;
    }

    void Update()
    {
        // Apropar la posició actual a l'objectiu amb animació
        currentPosition = Mathf.Lerp(currentPosition, targetPosition, moveSpeed * Time.deltaTime);

        // Moure el marcador a la posició actual
        marker.anchorMin = new Vector2(currentPosition, 0f);
        marker.anchorMax = new Vector2(currentPosition, 1f);
        marker.anchoredPosition = new Vector2(0f, marker.anchoredPosition.y);
    }

    void UpdateUI(float worldState)
    {
        // Convertir l'estat (-1 a 1) a posició dins la barra (0 a 1)
        targetPosition = (worldState + 1f) / 2f;

        // Canviar el text i el color segons l'estat
        if (worldState < 0f)
        {
            stateLabel.text = "DYSTOPIC";
            stateLabel.color = dystopicColor;
        }
        else if (worldState > 0f)
        {
            stateLabel.text = "UTOPIC";
            stateLabel.color = utopicColor;
        }
        else
        {
            stateLabel.text = "NEUTRAL";
            stateLabel.color = neutralColor;
        }
    }
}