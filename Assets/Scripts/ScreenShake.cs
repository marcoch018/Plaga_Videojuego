using UnityEngine;

/// <summary>
/// Efecto de temblor de cámara (Screen Shake) para impactos, explosiones y disparos pesados (Game Feel).
/// Añade inercia y visceralidad al combate militar.
/// </summary>
public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instancia;

    [Header("Configuración")]
    public float decaimiento = 4f;

    Vector3 posicionOriginal;
    float trauma;
    Transform camTransform;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(this); return; }

        camTransform = transform;
        posicionOriginal = camTransform.localPosition;
    }

    void Update()
    {
        if (trauma > 0f)
        {
            float sacudida = trauma * trauma; // Respuesta cuadrática
            float offsetX = (Mathf.PerlinNoise(Time.time * 25f, 0f) * 2f - 1f) * sacudida * 0.5f;
            float offsetY = (Mathf.PerlinNoise(0f, Time.time * 25f) * 2f - 1f) * sacudida * 0.5f;

            camTransform.localPosition = new Vector3(posicionOriginal.x + offsetX, posicionOriginal.y + offsetY, posicionOriginal.z);
            trauma = Mathf.MoveTowards(trauma, 0f, Time.deltaTime * decaimiento);
        }
        else
        {
            posicionOriginal = camTransform.localPosition;
        }
    }

    public void Sacudir(float intensidad = 0.35f)
    {
        trauma = Mathf.Clamp01(trauma + intensidad);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
