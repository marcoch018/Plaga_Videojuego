using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ProyectilAvispa : MonoBehaviour
{
    public float velocidad = 10f;
    public float dano = 12f;
    public float tiempoVida = 4f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Configurar(Vector2 direccion, float velocidadDisparo, float danoDisparo)
    {
        velocidad = velocidadDisparo;
        dano = danoDisparo;
        transform.right = direccion.normalized;
    }

    void Start()
    {
        rb.velocity = transform.right * velocidad;
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        var vida = otro.GetComponentInParent<VidaJugador>();
        if (vida == null) vida = otro.GetComponentInChildren<VidaJugador>();

        if (vida != null)
        {
            vida.RecibirDano(dano);
            Destroy(gameObject);
            return;
        }

        // Si choca con un muro sólido que no sea trigger ni otro enemigo (IDanable)
        if (!otro.isTrigger && otro.GetComponentInParent<IDanable>() == null)
        {
            Destroy(gameObject);
        }
    }
}