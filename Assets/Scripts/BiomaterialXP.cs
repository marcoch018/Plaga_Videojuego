using UnityEngine;

/// <summary>
/// Orbe o cápsula de biomaterial / XP que droppean los insectos al morir (HU-08).
/// Se desplaza suavemente hacia el jugador al entrar en su radio de atracción.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class BiomaterialXP : MonoBehaviour
{
    [Header("Configuración XP")]
    public int xp = 10;
    public float radioAtraccion = 4f;
    public float velocidadAtraccion = 8f;
    public float aceleracion = 15f;

    Transform jugador;
    Collider2D col;
    float velocidadActual;
    bool siendoAtraido;
    bool recolectado;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
    }

    void Update()
    {
        if (recolectado) return;

        if (jugador == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
            return;
        }

        float distSqr = (jugador.position - transform.position).sqrMagnitude;
        if (!siendoAtraido && distSqr <= radioAtraccion * radioAtraccion)
        {
            siendoAtraido = true;
        }

        if (siendoAtraido)
        {
            velocidadActual = Mathf.MoveTowards(velocidadActual, velocidadAtraccion, aceleracion * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, jugador.position, velocidadActual * Time.deltaTime);

            if (distSqr < 0.25f)
            {
                Recolectar();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (recolectado) return;
        if (otro.CompareTag("Player"))
        {
            Recolectar();
        }
    }

    void Recolectar()
    {
        if (recolectado) return;
        recolectado = true;

        AudioManager.Instancia?.PlayXP();
        ControladorExperiencia.Instancia?.SumarXP(xp);
        Destroy(gameObject);
    }
}
