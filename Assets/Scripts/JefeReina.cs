using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Jefe Final: La Reina Mutante (HU-14).
/// Posee patrones de embestida pesada, ráfaga de aguijones radiales e invocación de enjambres menores.
/// Al ser derrotada, desata la pantalla de Victoria (HU-16).
/// </summary>
[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class JefeReina : MonoBehaviour, IDanable
{
    [Header("Estadísticas del Jefe")]
    public float vidaMaxima = 600f;
    public float vida = 600f;
    public float velocidadBase = 2f;
    public float velocidadEmbestida = 6f;
    public float danoPorContacto = 20f;

    [Header("Invocación de Enjambre")]
    public GameObject prefabEsbirroLarva;
    public GameObject prefabEsbirroAvispa;
    public int esbirrosPorInvocacion = 3;
    public float intervaloInvocacion = 12f;

    [Header("Ataque de Aguijones / Esporas")]
    public GameObject prefabProyectil;
    public int proyectilesRadial = 8;
    public float cadenciaAtaqueDistancia = 5f;

    [Header("UI Barra de Vida de Jefe")]
    public GameObject contenedorBarraJefe;
    public Image barraVidaRelleno;
    public TMP_Text textoNombreJefe;

    [Header("Recompensas")]
    public GameObject prefabBiomaterial;
    public int xpOtorgada = 200;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Transform jugador;
    float proximaInvocacion;
    float proximoAtaqueDistancia;
    float proximaEmbestida;
    bool embistiendo;
    bool derrotada;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;
        vida = vidaMaxima;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;

        proximaInvocacion = Time.time + 6f;
        proximoAtaqueDistancia = Time.time + 3f;
        proximaEmbestida = Time.time + 8f;

        if (contenedorBarraJefe != null) contenedorBarraJefe.SetActive(true);
        if (textoNombreJefe != null) textoNombreJefe.text = "LA REINA MUTANTE";
        ActualizarBarraVida();
    }

    void Update()
    {
        if (derrotada || (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado))
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (jugador == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
            return;
        }

        // Volteo de sprite según posición del jugador
        if (sr != null)
        {
            sr.flipX = (jugador.position.x < transform.position.x);
        }

        // Patrón 1: Embestida periódica
        if (Time.time >= proximaEmbestida && !embistiendo)
        {
            StartCoroutine(RutinaEmbestida());
            proximaEmbestida = Time.time + 10f;
        }

        // Patrón 2: Invocación de esbirros
        if (Time.time >= proximaInvocacion && !embistiendo)
        {
            InvocarEnjambre();
            proximaInvocacion = Time.time + intervaloInvocacion;
        }

        // Patrón 3: Ráfaga radial de proyectiles
        if (Time.time >= proximoAtaqueDistancia && !embistiendo)
        {
            DispararRafagaRadial();
            proximoAtaqueDistancia = Time.time + cadenciaAtaqueDistancia;
        }

        if (!embistiendo)
        {
            Vector2 dir = ((Vector2)(jugador.position - transform.position)).normalized;
            rb.velocity = dir * velocidadBase;
        }
    }

    IEnumerator RutinaEmbestida()
    {
        embistiendo = true;
        rb.velocity = Vector2.zero;
        sr.color = Color.yellow;
        yield return new WaitForSeconds(0.8f);

        sr.color = Color.white;
        Vector2 dirEmbestida = ((Vector2)(jugador.position - transform.position)).normalized;
        rb.velocity = dirEmbestida * velocidadEmbestida;

        yield return new WaitForSeconds(1.2f);
        rb.velocity = Vector2.zero;
        embistiendo = false;
    }

    void InvocarEnjambre()
    {
        for (int i = 0; i < esbirrosPorInvocacion; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * 2.5f;
            Vector3 pos = transform.position + (Vector3)offset;
            GameObject prefabAEspawnear = (i % 2 == 0 && prefabEsbirroAvispa != null)
                ? prefabEsbirroAvispa
                : prefabEsbirroLarva;

            if (prefabAEspawnear != null)
            {
                Instantiate(prefabAEspawnear, pos, Quaternion.identity);
            }
        }
    }

    void DispararRafagaRadial()
    {
        if (prefabProyectil == null) return;

        float pasoAngulo = 360f / proyectilesRadial;
        for (int i = 0; i < proyectilesRadial; i++)
        {
            float ang = i * pasoAngulo;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            var proy = Instantiate(prefabProyectil, transform.position, Quaternion.FromToRotation(Vector2.right, dir));
            var pAvispa = proy.GetComponent<ProyectilAvispa>();
            if (pAvispa != null) pAvispa.Configurar(dir, 8f, 15f);
        }
    }

    public void RecibirDano(float cantidad)
    {
        if (derrotada || cantidad <= 0f) return;
        vida = Mathf.Max(0f, vida - cantidad);
        ActualizarBarraVida();

        if (vida <= 0f)
        {
            Morir();
        }
    }

    void ActualizarBarraVida()
    {
        if (barraVidaRelleno != null)
        {
            barraVidaRelleno.fillAmount = Mathf.Clamp01(vida / vidaMaxima);
        }
    }

    void Morir()
    {
        if (derrotada) return;
        derrotada = true;

        if (contenedorBarraJefe != null) contenedorBarraJefe.SetActive(false);
        HUDManager.Instancia?.AddBaja();

        if (prefabBiomaterial != null)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 dispersion = transform.position + (Vector3)Random.insideUnitCircle * 1.5f;
                var drop = Instantiate(prefabBiomaterial, dispersion, Quaternion.identity);
                var xpItem = drop.GetComponent<BiomaterialXP>();
                if (xpItem != null) xpItem.xp = xpOtorgada / 5;
            }
        }
        else
        {
            ControladorExperiencia.Instancia?.SumarXP(xpOtorgada);
        }

        // Registrar victoria y desplegar pantalla final de victoria (HU-16)
        GuardadoPersistente.Instancia?.RegistrarPartida(true);
        VictoriaUI.Instancia?.Mostrar();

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
