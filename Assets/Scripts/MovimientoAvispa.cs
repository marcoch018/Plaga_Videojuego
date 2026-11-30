using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class MovimientoAvispa : MonoBehaviour, IDanable
{
    [Header("Patrulla")]
    public float velocidadPatrulla = 3f;
    public float distanciaWaypoint = 0.35f;

    [Header("Deteccion y ataque")]
    public float radioDeteccion = 8f;
    public float radioPerdida = 12f;
    public float distanciaAtaque = 5f;
    public float toleranciaDistanciaAtaque = 0.35f;
    public float cadenciaDisparo = 1.2f;
    public float velocidadProyectil = 10f;
    public float danoProyectil = 12f;
    public float multiplicadorPrediccion = 1f;
    public GameObject prefabProyectil;

    [Header("Vida")]
    public float vidaMaxima = 40f;
    public float vida = 40f;
    public float danoAlJugador = 8f;
    public float cooldownDano = 0.8f;

    [Header("Feedback")]
    public Color colorDano = Color.red;
    public float tiempoFlash = 0.1f;

    [Header("Recompensas (XP)")]
    public GameObject prefabBiomaterial;
    public int xpOtorgada = 25;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Transform objetivo;
    readonly List<Transform> waypoints = new List<Transform>();
    Vector2 velocidad;
    int waypointActual;
    float proximoDisparo;
    float proximoDanoPermitido;
    float flashTimer;
    bool atacando;
    bool estaMuerta;
    SpriteAnimador animador; 

    FlockingAgente flocking;
    public float influenciaFlocking = 0.25f;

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
        flocking = GetComponent<FlockingAgente>();
    }

    void Start()
    {
        objetivo = EncontrarJugador();
        CargarWaypoints();
        waypointActual = BuscarWaypointInicial();
    }

    void Update()
    {
        if (estaMuerta) return;

        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado)
        {
            velocidad = Vector2.zero;
            return;
        }

        if (objetivo == null) objetivo = EncontrarJugador();
        if (objetivo == null)
        {
            velocidad = Vector2.zero;
            return;
        }

        float distancia = Vector2.Distance(transform.position, objetivo.position);
        if (!atacando && distancia <= radioDeteccion) atacando = true;
        else if (atacando && distancia >= radioPerdida) atacando = false;

        if (atacando) ActualizarAtaque(distancia);
        else ActualizarPatrulla();

        if (flocking != null)
        {
            velocidad = Vector2.ClampMagnitude(
                velocidad + flocking.Calcular(velocidad, velocidadPatrulla, atacando) * influenciaFlocking,
                velocidadPatrulla * 1.25f);
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            sr.color = Color.Lerp(Color.white, colorDano, flashTimer / tiempoFlash);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = velocidad;
    }

    void ActualizarPatrulla()
    {
        if (waypoints.Count == 0)
        {
            velocidad = Vector2.zero;
            return;
        }

        Vector2 destino = waypoints[waypointActual].position;
        Vector2 offset = destino - (Vector2)transform.position;
        if (offset.magnitude <= distanciaWaypoint)
        {
            waypointActual = (waypointActual + 1) % waypoints.Count;
            destino = waypoints[waypointActual].position;
            offset = destino - (Vector2)transform.position;
        }

        velocidad = offset.sqrMagnitude > 0.001f
            ? offset.normalized * velocidadPatrulla
            : Vector2.zero;
        VoltearSegunMovimiento();
    }

    void ActualizarAtaque(float distancia)
    {
        Vector2 haciaJugador = (Vector2)objetivo.position - rb.position;
        Vector2 direccion = haciaJugador.sqrMagnitude > 0.001f
            ? haciaJugador.normalized
            : Vector2.right;
        Vector2 posicionDeseada = (Vector2)objetivo.position - direccion * distanciaAtaque;
        Vector2 offset = posicionDeseada - rb.position;

        if (distancia > distanciaAtaque + toleranciaDistanciaAtaque)
            velocidad = offset.normalized * velocidadPatrulla;
        else if (distancia < distanciaAtaque - toleranciaDistanciaAtaque)
            velocidad = -direccion * velocidadPatrulla;
        else
            velocidad = Vector2.zero;

        VoltearSegunMovimiento();

        if (distancia <= distanciaAtaque + toleranciaDistanciaAtaque &&
            Time.time >= proximoDisparo)
        {
            DispararPredictivo();
            proximoDisparo = Time.time + cadenciaDisparo;
        }
    }

    void DispararPredictivo()
    {
        if (prefabProyectil == null) return;

        Vector2 posicionObjetivo = objetivo.position;
        var objetivoRb = objetivo.GetComponent<Rigidbody2D>();
        if (objetivoRb != null)
        {
            float tiempoVuelo = Vector2.Distance(transform.position, posicionObjetivo) /
                                 Mathf.Max(0.01f, velocidadProyectil);
            posicionObjetivo += objetivoRb.velocity * tiempoVuelo * multiplicadorPrediccion;
        }

        Vector2 direccion = posicionObjetivo - (Vector2)transform.position;
        if (direccion.sqrMagnitude <= 0.001f) return;

        var proyectil = Instantiate(prefabProyectil, transform.position,
            Quaternion.FromToRotation(Vector2.right, direccion));
        var comportamiento = proyectil.GetComponent<ProyectilAvispa>();
        if (comportamiento != null)
            comportamiento.Configurar(direccion, velocidadProyectil, danoProyectil);
    }

    void CargarWaypoints()
    {
        var puntos = Resources.FindObjectsOfTypeAll<PuntoDeSpawn>();
        Array.Sort(puntos, (a, b) => string.CompareOrdinal(a.name, b.name));
        foreach (var punto in puntos)
        {
            if (punto.gameObject.scene.IsValid())
                waypoints.Add(punto.transform);
        }
    }

    int BuscarWaypointInicial()
    {
        if (waypoints.Count == 0) return 0;

        int indice = 0;
        float distancia = float.PositiveInfinity;
        for (int i = 0; i < waypoints.Count; i++)
        {
            float distanciaActual = ((Vector2)waypoints[i].position - rb.position).sqrMagnitude;
            if (distanciaActual < distancia)
            {
                distancia = distanciaActual;
                indice = i;
            }
        }
        return indice;
    }

    Transform EncontrarJugador()
    {
        var jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) return jugador.transform;

        var vidas = Resources.FindObjectsOfTypeAll<VidaJugador>();
        foreach (var vidaJugador in vidas)
        {
            if (vidaJugador.gameObject.scene.IsValid())
                return vidaJugador.transform;
        }
        return null;
    }

    void VoltearSegunMovimiento()
    {
        if (Mathf.Abs(velocidad.x) > 0.01f) sr.flipX = velocidad.x < 0f;
    }

    public void RecibirDano(float cantidad)
    {
        if (estaMuerta || cantidad <= 0f) return;
        vida = Mathf.Max(0f, vida - cantidad);
        sr.color = colorDano;
        flashTimer = tiempoFlash;
        AudioManager.Instancia?.PlayImpacto();

        if (vida <= 0f)
        {
            Morir();
        }
    }

    void Morir()
    {
        if (estaMuerta) return;
        estaMuerta = true;

        AudioManager.Instancia?.PlayMuerteInsecto();
        HUDManager.Instancia?.AddBaja();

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

        velocidad = Vector2.zero;
        rb.simulated = false; 
        var flock = GetComponent<FlockingAgente>();
        if (flock != null) flock.enabled = false;      // sin colisión ni movimiento
        sr.color = Color.white;     // quita el tinte rojo del golpe

        if (animador != null)
        {
            animador.Reproducir("Muerte", true);
            Destroy(gameObject, 0.8f);   // 8 frames ÷ 12 fps ≈ 0.67 s
        }
        else
        {
            Destroy(gameObject);
        }   
    }

    void OnCollisionStay2D(Collision2D col)
    {
        var vidaJugador = col.gameObject.GetComponentInParent<VidaJugador>();
        if (vidaJugador == null || Time.time < proximoDanoPermitido) return;

        vidaJugador.RecibirDano(danoAlJugador);
        proximoDanoPermitido = Time.time + cooldownDano;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioPerdida);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}
