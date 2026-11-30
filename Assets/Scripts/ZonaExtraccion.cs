using UnityEngine;

/// <summary>
/// Zona de extracción táctica militar o punto de evacuación hacia el siguiente escenario (HU-13 / HU-16).
/// Se activa tras sobrevivir el tiempo objetivo de la zona o derrotar amenazas clave.
/// Cuenta con baliza visual militar procedural y soporte para feedback sonoro y transiciones.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class ZonaExtraccion : MonoBehaviour
{
    [Header("Configuración")]
    public float radio = 2.8f;
    public string siguienteEscena = "";
    public bool esExtraccionFinal = false;

    [Header("Efecto Visual (Baliza)")]
    public SpriteRenderer visualBaliza;
    public Color colorBaliza = new Color(0.2f, 0.95f, 0.45f, 0.85f);
    public float velocidadPulso = 3.5f;

    CircleCollider2D col;
    bool activada = false;
    bool jugadorEvacuado;
    Transform transformVisual;

    void Awake()
    {
        col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = radio;

        AsegurarVisualBaliza();
        ActivarZona(activada);
    }

    void Start()
    {
        // Si no fue inicializada por GestorEscenarios, mantener estado
        ActualizarVisibilidad();
    }

    void Update()
    {
        if (!activada) return;

        if (transformVisual != null)
        {
            // Rotación suave del halo militar
            transformVisual.Rotate(0, 0, 35f * Time.deltaTime);

            // Pulso de escala y brillo
            float factor = 1f + Mathf.Sin(Time.time * velocidadPulso) * 0.12f;
            transformVisual.localScale = new Vector3(factor * radio, factor * radio, 1f);
        }

        if (visualBaliza != null)
        {
            float alpha = 0.45f + Mathf.PingPong(Time.time * velocidadPulso, 0.45f);
            Color c = colorBaliza;
            c.a = alpha;
            visualBaliza.color = c;
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (jugadorEvacuado || !activada) return;

        if (otro.CompareTag("Player"))
        {
            Evacuar();
        }
    }

    void Evacuar()
    {
        jugadorEvacuado = true;
        Debug.Log($"[ZonaExtraccion] ¡Soldado en zona de evacuación! Iniciando transición hacia: {(esExtraccionFinal ? "VICTORIA" : siguienteEscena)}");

        AudioManager.Instancia?.PlayTransicion();
        HUDManager.Instancia?.MostrarTransmision("EVACUACIÓN TÁCTICA", "Despliegue confirmado. Descendiendo al siguiente sector...", 3.5f);

        if (esExtraccionFinal || string.IsNullOrEmpty(siguienteEscena))
        {
            GestorEscenarios.Instancia?.LograrExtraccion();
        }
        else
        {
            GestorEscenarios.Instancia?.CargarEscenario(siguienteEscena);
        }
    }

    public void ActivarZona(bool activa)
    {
        activada = activa;
        if (col != null) col.enabled = activa;
        ActualizarVisibilidad();

        if (activa)
        {
            Debug.Log("[ZonaExtraccion] ¡Baliza de extracción activada en coordenadas: " + transform.position);
        }
    }

    void ActualizarVisibilidad()
    {
        if (visualBaliza != null) visualBaliza.enabled = activada;
        if (transformVisual != null) transformVisual.gameObject.SetActive(activada);
    }

    void AsegurarVisualBaliza()
    {
        if (visualBaliza == null)
        {
            visualBaliza = GetComponent<SpriteRenderer>();
        }

        if (visualBaliza == null)
        {
            var hijoVisual = transform.Find("VisualBaliza");
            if (hijoVisual != null)
            {
                visualBaliza = hijoVisual.GetComponent<SpriteRenderer>();
                transformVisual = hijoVisual;
            }
            else
            {
                var go = new GameObject("VisualBaliza", typeof(SpriteRenderer));
                go.transform.SetParent(transform, false);
                visualBaliza = go.GetComponent<SpriteRenderer>();
                transformVisual = go.transform;
            }
        }
        else
        {
            transformVisual = visualBaliza.transform;
        }

        if (visualBaliza.sprite == null)
        {
            visualBaliza.sprite = GenerarSpriteBalizaProcedural();
            visualBaliza.sortingOrder = 2; // Sobre el suelo pero bajo personajes
        }

        visualBaliza.color = colorBaliza;
        transformVisual.localScale = new Vector3(radio, radio, 1f);
    }

    Sprite GenerarSpriteBalizaProcedural()
    {
        int tam = 128;
        var tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Vector2 centro = new Vector2(tam * 0.5f, tam * 0.5f);
        float rMax = tam * 0.48f;

        for (int y = 0; y < tam; y++)
        {
            for (int x = 0; x < tam; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), centro);
                if (d > rMax)
                {
                    tex.SetPixel(x, y, Color.clear);
                }
                else
                {
                    // Anillo exterior brillante + cruz táctica interior + núcleo
                    float distNorm = d / rMax;
                    float ring1 = Mathf.Abs(distNorm - 0.95f) < 0.05f ? 1f : 0f;
                    float ring2 = Mathf.Abs(distNorm - 0.60f) < 0.04f ? 0.7f : 0f;
                    float cross = (Mathf.Abs(x - centro.x) <= 2 || Mathf.Abs(y - centro.y) <= 2) ? 0.6f : 0f;
                    float core = Mathf.Clamp01(1f - (distNorm * 2.2f));

                    float val = Mathf.Clamp01(ring1 + ring2 + cross * 0.5f + core * 0.8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, val));
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 100f);
    }
}
