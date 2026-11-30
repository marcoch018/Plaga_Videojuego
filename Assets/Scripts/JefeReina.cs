using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Jefe Final: La Reina Mutante (HU-14).
/// Posee patrulla/persecución activa, embestida pesada, ráfaga de aguijones radiales,
/// invocación de enjambres menores, Fase 2 (Furia) y transiciones completas de SpriteAnimador.
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class JefeReina : MonoBehaviour, IDanable
{
    [Header("Estadísticas del Jefe")]
    public float vidaMaxima = 650f;
    public float vida = 650f;
    public float velocidadBase = 2.6f;
    public float velocidadEmbestida = 7.5f;
    public float danoPorContacto = 20f;

    [Header("Invocación de Enjambre")]
    public GameObject prefabEsbirroLarva;
    public GameObject prefabEsbirroAvispa;
    public int esbirrosPorInvocacion = 3;
    public float intervaloInvocacion = 10f;

    [Header("Ataque de Aguijones / Esporas")]
    public GameObject prefabProyectil;
    public int proyectilesRadial = 8;
    public float cadenciaAtaqueDistancia = 4.2f;

    [Header("UI Barra de Vida de Jefe")]
    public GameObject contenedorBarraJefe;
    public Image barraVidaRelleno;
    public TMP_Text textoNombreJefe;

    [Header("Recompensas")]
    public GameObject prefabBiomaterial;
    public int xpOtorgada = 200;

    Rigidbody2D rb;
    SpriteRenderer sr;
    SpriteAnimador animador;
    Transform jugador;

    Vector2 velocidadActual;
    float proximaInvocacion;
    float proximoAtaqueDistancia;
    float proximaEmbestida;
    float flashTimer;
    float bloqueoAnimacionHasta;
    bool embistiendo;
    bool faseFuria;
    bool derrotada;

    Color colorBase = Color.white;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animador = GetComponent<SpriteAnimador>();

        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.drag = 0f;

        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = false;

        vida = vidaMaxima;
    }

    void Start()
    {
        jugador = EncontrarJugador();

        proximaInvocacion = Time.time + 3.5f;
        proximoAtaqueDistancia = Time.time + 2.5f;
        proximaEmbestida = Time.time + 6f;

        if (contenedorBarraJefe != null) contenedorBarraJefe.SetActive(true);
        if (textoNombreJefe != null) textoNombreJefe.text = "LA REINA MUTANTE";
        ActualizarBarraVida();

        if (animador != null) animador.Reproducir("Caminar");
    }

    Transform EncontrarJugador()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) return p.transform;

        var mov = FindObjectOfType<MovimientoJugador>();
        if (mov != null) return mov.transform;

        var vidaJ = FindObjectOfType<VidaJugador>();
        if (vidaJ != null) return vidaJ.transform;

        return null;
    }

    void Update()
    {
        if (derrotada || (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado))
        {
            velocidadActual = Vector2.zero;
            return;
        }

        if (jugador == null)
        {
            jugador = EncontrarJugador();
            if (jugador == null)
            {
                velocidadActual = Vector2.zero;
                return;
            }
        }

        // Volteo de sprite según posición del jugador
        if (sr != null && Mathf.Abs(jugador.position.x - transform.position.x) > 0.05f)
        {
            sr.flipX = (jugador.position.x < transform.position.x);
        }

        // Recuperación de flash de daño
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (sr != null)
                sr.color = Color.Lerp(colorBase, Color.white, flashTimer / 0.1f);
        }
        else if (!embistiendo && sr != null)
        {
            sr.color = colorBase;
        }

        // Patrón 1: Embestida periódica
        if (Time.time >= proximaEmbestida && !embistiendo)
        {
            StartCoroutine(RutinaEmbestida());
            proximaEmbestida = Time.time + (faseFuria ? 6.5f : 9f);
        }

        // Patrón 2: Invocación de esbirros
        if (Time.time >= proximaInvocacion && !embistiendo)
        {
            InvocarEnjambre();
            proximaInvocacion = Time.time + (faseFuria ? intervaloInvocacion * 0.75f : intervaloInvocacion);
        }

        // Patrón 3: Ráfaga radial de proyectiles
        if (Time.time >= proximoAtaqueDistancia && !embistiendo)
        {
            DispararRafagaRadial();
            proximoAtaqueDistancia = Time.time + (faseFuria ? cadenciaAtaqueDistancia * 0.7f : cadenciaAtaqueDistancia);
        }

        // Persecución continua cuando no está en medio de una embestida
        if (!embistiendo)
        {
            Vector2 diff = (Vector2)(jugador.position - transform.position);
            if (diff.sqrMagnitude > 0.1f)
            {
                float vel = faseFuria ? velocidadBase * 1.35f : velocidadBase;
                velocidadActual = diff.normalized * vel;
            }
            else
            {
                velocidadActual = Vector2.zero;
            }

            if (animador != null && Time.time >= bloqueoAnimacionHasta)
            {
                animador.Reproducir(velocidadActual.sqrMagnitude > 0.05f ? "Caminar" : "Idle");
            }
        }
    }

    void FixedUpdate()
    {
        if (rb != null && rb.simulated)
        {
            rb.velocity = velocidadActual;
        }
    }

    IEnumerator RutinaEmbestida()
    {
        embistiendo = true;
        velocidadActual = Vector2.zero;
        if (sr != null) sr.color = new Color(1f, 0.85f, 0.2f);
        if (animador != null) animador.Reproducir("Idle", true);
        AudioManager.Instancia?.PlayRugidoReina();

        yield return new WaitForSeconds(0.65f);

        if (derrotada) yield break;
        if (sr != null) sr.color = colorBase;
        if (animador != null) animador.Reproducir("Embestida", true);

        Vector2 dirEmbestida = jugador != null
            ? ((Vector2)(jugador.position - transform.position)).normalized
            : Vector2.down;

        float velEmb = faseFuria ? velocidadEmbestida * 1.25f : velocidadEmbestida;
        velocidadActual = dirEmbestida * velEmb;

        yield return new WaitForSeconds(1.1f);

        velocidadActual = Vector2.zero;
        embistiendo = false;
        if (!derrotada && animador != null) animador.Reproducir("Caminar");
    }

    void InvocarEnjambre()
    {
        if (animador != null)
        {
            animador.Reproducir("Ataque", true);
            bloqueoAnimacionHasta = Time.time + 0.65f;
        }

        for (int i = 0; i < esbirrosPorInvocacion; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * 2.2f;
            Vector3 pos = transform.position + (Vector3)offset;
            GameObject prefabAEspawnear = (i % 2 == 0 && prefabEsbirroAvispa != null)
                ? prefabEsbirroAvispa
                : (prefabEsbirroLarva != null ? prefabEsbirroLarva : prefabEsbirroAvispa);

            if (prefabAEspawnear != null)
            {
                Instantiate(prefabAEspawnear, pos, Quaternion.identity);
            }
        }
    }

    void DispararRafagaRadial()
    {
        if (prefabProyectil == null) return;

        if (animador != null)
        {
            animador.Reproducir("Ataque", true);
            bloqueoAnimacionHasta = Time.time + 0.65f;
        }

        int cantidad = faseFuria ? proyectilesRadial + 4 : proyectilesRadial;
        float pasoAngulo = 360f / cantidad;
        float offsetInicial = faseFuria ? Random.Range(0f, 30f) : 0f;

        for (int i = 0; i < cantidad; i++)
        {
            float ang = offsetInicial + (i * pasoAngulo);
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            var proy = Instantiate(prefabProyectil, transform.position, Quaternion.FromToRotation(Vector2.right, dir));
            var pAvispa = proy.GetComponent<ProyectilAvispa>();
            if (pAvispa != null) pAvispa.Configurar(dir, faseFuria ? 9.5f : 7.5f, 15f);
        }
    }

    public void RecibirDano(float cantidad)
    {
        if (derrotada || cantidad <= 0f) return;
        vida = Mathf.Max(0f, vida - cantidad);
        flashTimer = 0.1f;
        AudioManager.Instancia?.PlayImpacto();
        ActualizarBarraVida();

        // Activar Fase 2 (Furia) al bajar del 40% de vida
        if (!faseFuria && vida <= vidaMaxima * 0.40f)
        {
            faseFuria = true;
            colorBase = new Color(1f, 0.45f, 0.45f, 1f);
            if (textoNombreJefe != null) textoNombreJefe.text = "LA REINA MUTANTE [FURIA]";
            if (animador != null)
            {
                animador.Reproducir("Furia", true);
                bloqueoAnimacionHasta = Time.time + 0.9f;
            }
            AudioManager.Instancia?.PlayRugidoReina();
            ScreenShake.Instancia?.Sacudir(0.6f);
            HUDManager.Instancia?.MostrarTransmision("¡ALERTA BIOLÓGICA!", "La Reina ha entrado en estado de furia. ¡Extremen precauciones!", 4f);
        }

        if (vida <= 0f)
        {
            StartCoroutine(RutinaMuerte());
        }
    }

    void ActualizarBarraVida()
    {
        if (barraVidaRelleno != null)
        {
            barraVidaRelleno.fillAmount = Mathf.Clamp01(vida / vidaMaxima);
        }
    }

    IEnumerator RutinaMuerte()
    {
        if (derrotada) yield break;
        derrotada = true;
        velocidadActual = Vector2.zero;

        if (rb != null) rb.simulated = false;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (contenedorBarraJefe != null) contenedorBarraJefe.SetActive(false);
        HUDManager.Instancia?.AddBaja();

        AudioManager.Instancia?.PlayRugidoReina();
        AudioManager.Instancia?.PlayGranada();
        AudioManager.Instancia?.PlayVictoria();
        ScreenShake.Instancia?.Sacudir(0.85f);

        foreach (var spawner in FindObjectsOfType<PuntoDeSpawn>())
            spawner.enabled = false;

        foreach (var e in FindObjectsOfType<MovimientoEnemigo>())
            e.RecibirDano(999f);

        foreach (var a in FindObjectsOfType<MovimientoAvispa>())
            a.RecibirDano(999f);

        if (prefabBiomaterial != null)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 dispersion = transform.position + (Vector3)Random.insideUnitCircle * 2.5f;
                var drop = Instantiate(prefabBiomaterial, dispersion, Quaternion.identity);
                var xpItem = drop.GetComponent<BiomaterialXP>();
                if (xpItem != null) xpItem.xp = xpOtorgada / 8;
            }
        }
        else
        {
            ControladorExperiencia.Instancia?.SumarXP(xpOtorgada);
        }

        if (sr != null) sr.color = Color.white;
        if (animador != null)
        {
            animador.Reproducir("Muerte", true);
            yield return new WaitForSeconds(1.05f);
        }

        GuardadoPersistente.Instancia?.RegistrarPartida(true);
        VictoriaUI.Instancia?.MostrarVictoriaFinal();
        Destroy(gameObject);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (derrotada) return;
        var vidaJ = col.gameObject.GetComponentInParent<VidaJugador>();
        if (vidaJ == null) vidaJ = col.gameObject.GetComponentInChildren<VidaJugador>();
        if (vidaJ != null)
        {
            vidaJ.RecibirDano(danoPorContacto);
        }
    }
}