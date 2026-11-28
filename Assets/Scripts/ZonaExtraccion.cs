using UnityEngine;

/// <summary>
/// Zona de extracción táctica militar o punto de evacuación hacia el siguiente escenario (HU-13 / HU-16).
/// Se activa tras sobrevivir el tiempo objetivo de la zona o derrotar amenazas clave.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class ZonaExtraccion : MonoBehaviour
{
    [Header("Configuración")]
    public float radio = 2.5f;
    public string siguienteEscena = "";
    public bool esExtraccionFinal = false;

    [Header("Efecto Visual (Baliza)")]
    public SpriteRenderer visualBaliza;
    public Color colorBaliza = new Color(0.2f, 0.9f, 0.4f, 0.75f);
    public float velocidadPulso = 3f;

    CircleCollider2D col;
    bool activada = true;
    bool jugadorEvacuado;

    void Awake()
    {
        col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = radio;
    }

    void Update()
    {
        if (visualBaliza != null)
        {
            float alpha = 0.4f + Mathf.PingPong(Time.time * velocidadPulso, 0.5f);
            Color c = colorBaliza;
            c.a = alpha;
            visualBaliza.color = c;
            transform.Rotate(0, 0, 45f * Time.deltaTime);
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
        Debug.Log("[ZonaExtraccion] ¡Soldado en zona de evacuación! Iniciando extracción...");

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
        gameObject.SetActive(activa);
    }
}
