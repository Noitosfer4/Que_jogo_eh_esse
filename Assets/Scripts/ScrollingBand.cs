using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollingBand : MonoBehaviour
{
    [Tooltip("Velocidade do movimento horizontal")]
    [SerializeField] private float speed = 0.2f;

    private RawImage rawImage;
    private Rect uvRect;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        uvRect = rawImage.uvRect;
    }

    private void Update()
    {
        // Incrementa o offset X com base no tempo
        uvRect.x -= speed * Time.unscaledDeltaTime;

        // Mantém o valor entre 0 e 1 para evitar overflow numérico
        if (uvRect.x > 1f) uvRect.x -= 1f;
        else if (uvRect.x < 0f) uvRect.x += 1f;

        rawImage.uvRect = uvRect;
    }
}