using UnityEngine;

/// <summary>
/// Granada arrojadiza con daño en área (HU-11).
/// Detona al agotarse su fusible o por proximidad e inflige daño radial a todos los IDanable.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Granada : MonoBehaviour
{
    [Header("Configuración de Explosión")]
    public float dano = 80f;
    public float radioExplosion = 3.5f;
    public float tiempoFusible = 0.85f;
    public float velocidadLanzamiento = 12f;

    [Header("Visual")]
    public GameObject prefabEfectoExplosion;
    public Color colorExplosion = new Color(1f, 0.5f, 0.1f, 0.85f);

    Rigidbody2D rb;
    float tiempoDetonacion;
    bool haExplotado;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.drag = 1.5f; // Frenado suave
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Lanzar(Vector2 direccion)
    {
        rb.velocity = direccion.normalized * velocidadLanzamiento;
        tiempoDetonacion = Time.time + tiempoFusible;
    }

    void Update()
    {
        if (haExplotado) return;

        if (Time.time >= tiempoDetonacion)
        {
            Explotar();
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (haExplotado) return;
        if (otro.CompareTag("Player")) return;

        // Si colisiona con un enemigo antes del fusible, detona de inmediato
        if (otro.GetComponentInParent<IDanable>() != null || otro.GetComponentInChildren<IDanable>() != null)
        {
            Explotar();
        }
    }

    void Explotar()
    {
        if (haExplotado) return;
        haExplotado = true;

        AudioManager.Instancia?.PlayGranada();
        ScreenShake.Instancia?.Sacudir(0.50f);

        // Dañar a todos los IDanable en el radio de la explosión
        Collider2D[] impactos = Physics2D.OverlapCircleAll(transform.position, radioExplosion);
        var danados = new System.Collections.Generic.HashSet<IDanable>();

        foreach (var col in impactos)
        {
            if (col.CompareTag("Player")) continue;

            var danable = col.GetComponentInParent<IDanable>();
            if (danable == null) danable = col.GetComponentInChildren<IDanable>();

            if (danable != null && danados.Add(danable))
            {
                danable.RecibirDano(dano);
            }
        }

        if (prefabEfectoExplosion != null)
        {
            Instantiate(prefabEfectoExplosion, transform.position, Quaternion.identity);
        }
        else
        {
            // Efecto de explosión dinámico mediante GameObject temporal con Sprite circular
            CrearOndaVisual();
        }

        Destroy(gameObject);
    }

    void CrearOndaVisual()
    {
        var onda = GameObject.CreatePrimitive(PrimitiveType.Quad);
        onda.name = "OndaExplosion";
        onda.transform.position = transform.position;
        onda.transform.localScale = Vector3.one * (radioExplosion * 2f);

        var collider = onda.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        var mr = onda.GetComponent<MeshRenderer>();
        if (mr != null && mr.material != null)
        {
            mr.material.color = colorExplosion;
        }

        Destroy(onda, 0.18f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}
