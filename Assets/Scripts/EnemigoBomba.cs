using System.Collections;
using UnityEngine;

/// <summary>
/// Tercer arquetipo de enemigo: Escarabajo Kamikaze Ígneo.
/// Persigue al jugador y al entrar en radio de detonación se sobrecarga (0.7s) y explota con su animación ígnea.
/// Si es eliminado a disparos antes de detonar, reproduce su animación de muerte y daña solo a los enemigos cercanos.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemigoBomba : MonoBehaviour, IDanable
{
    [Header("Movimiento y Detección")]
    public float velocidad = 3.6f;
    public float radioDetonacion = 2.4f;
    public float tiempoSobrecarga = 0.70f;

    [Header("Explosión")]
    public float radioExplosion = 3.2f;
    public float danoJugador = 26f;
    public float danoEnemigos = 45f;

    [Header("Vida")]
    public float vidaMaxima = 35f;
    public float vida = 35f;

    [Header("Visual y Recompensas")]
    public Color colorBase = Color.white;
    public Color colorSobrecarga = new Color(1f, 0.75f, 0.35f, 1f);
    public GameObject prefabBiomaterial;
    public int xpOtorgada = 20;

    Rigidbody2D rb;
    SpriteRenderer sr;
    SpriteAnimador animador;
    Transform jugador;

    Vector2 velocidadActual;
    float flashTimer;
    bool sobrecargando;
    bool muerto;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animador = GetComponent<SpriteAnimador>();

        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;
        GetComponent<Collider2D>().isTrigger = false;

        vida = vidaMaxima;
        if (sr != null) sr.color = colorBase;
    }

    void Start()
    {
        jugador = EncontrarJugador();
        if (animador != null) animador.Reproducir("Caminar");
    }

    Transform EncontrarJugador()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) return p.transform;
        var mov = FindObjectOfType<MovimientoJugador>();
        return mov != null ? mov.transform : null;
    }

    void Update()
    {
        if (muerto) return;
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado)
        {
            velocidadActual = Vector2.zero;
            return;
        }

        if (jugador == null)
        {
            jugador = EncontrarJugador();
            if (jugador == null) return;
        }

        if (flashTimer > 0f && !sobrecargando)
        {
            flashTimer -= Time.deltaTime;
            sr.color = Color.Lerp(colorBase, new Color(1f, 0.4f, 0.4f, 1f), flashTimer / 0.1f);
        }

        if (sobrecargando) return;

        Vector2 diff = (Vector2)(jugador.position - transform.position);
        float dist = diff.magnitude;

        if (dist <= radioDetonacion)
        {
            StartCoroutine(RutinaSobrecarga());
            return;
        }

        velocidadActual = diff.normalized * velocidad;

        // El sprite de escarabajo.png mira hacia la izquierda por defecto: flipX = true cuando va a la derecha
        if (sr != null && Mathf.Abs(velocidadActual.x) > 0.01f)
            sr.flipX = velocidadActual.x > 0f;
    }

    void FixedUpdate()
    {
        if (rb != null && rb.simulated)
            rb.velocity = velocidadActual;
    }

    IEnumerator RutinaSobrecarga()
    {
        sobrecargando = true;
        velocidadActual = Vector2.zero;
        AudioManager.Instancia?.PlayAlerta();
        if (animador != null) animador.Reproducir("Sobrecarga", true);

        Vector3 escalaInicial = transform.localScale;
        float t = 0f;

        while (t < tiempoSobrecarga)
        {
            if (muerto) yield break;
            t += Time.deltaTime;
            float pulso = Mathf.PingPong(t * 18f, 1f);
            if (sr != null) sr.color = Color.Lerp(colorBase, colorSobrecarga, pulso);
            transform.localScale = escalaInicial * (1f + (t / tiempoSobrecarga) * 0.25f);
            yield return null;
        }

        Detonar(danarJugador: true, disparoJugador: false);
    }

    public void RecibirDano(float cantidad)
    {
        if (muerto || cantidad <= 0f) return;
        vida = Mathf.Max(0f, vida - cantidad);
        flashTimer = 0.1f;
        AudioManager.Instancia?.PlayImpacto();

        if (vida <= 0f)
        {
            Detonar(danarJugador: false, disparoJugador: true);
        }
    }

    void Detonar(bool danarJugador, bool disparoJugador)
    {
        if (muerto) return;
        muerto = true;
        velocidadActual = Vector2.zero;
        if (rb != null) rb.simulated = false;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        AudioManager.Instancia?.PlayGranada();
        ScreenShake.Instancia?.Sacudir(0.45f);
        HUDManager.Instancia?.AddBaja();

        // Daño radial
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radioExplosion);
        var yaDanados = new System.Collections.Generic.HashSet<IDanable>();

        foreach (var h in hits)
        {
            if (h.gameObject == gameObject) continue;

            if (danarJugador)
            {
                var vidaJ = h.GetComponentInParent<VidaJugador>() ?? h.GetComponentInChildren<VidaJugador>();
                if (vidaJ != null)
                {
                    vidaJ.RecibirDano(danoJugador);
                    continue;
                }
            }

            if (!h.CompareTag("Player"))
            {
                var danable = h.GetComponentInParent<IDanable>() ?? h.GetComponentInChildren<IDanable>();
                if (danable != null && yaDanados.Add(danable))
                {
                    danable.RecibirDano(danoEnemigos);
                }
            }
        }

        // Recompensa XP
        if (prefabBiomaterial != null)
        {
            var drop = Instantiate(prefabBiomaterial, transform.position, Quaternion.identity);
            var itemXP = drop.GetComponent<BiomaterialXP>();
            if (itemXP != null) itemXP.xp = xpOtorgada;
        }
        else
        {
            ControladorExperiencia.Instancia?.SumarXP(xpOtorgada);
        }

        if (animador != null)
        {
            sr.color = Color.white;
            if (disparoJugador && !sobrecargando)
            {
                animador.Reproducir("Muerte", true);
                Destroy(gameObject, 0.75f);
            }
            else
            {
                transform.localScale *= 1.35f; // La explosión ocupa más área visual
                animador.Reproducir("Explosion", true);
                Destroy(gameObject, 1.0f);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDetonacion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioExplosion);
    }
}