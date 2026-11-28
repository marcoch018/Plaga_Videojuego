using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Proyectil : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidad = 15f;
    public float dano = 25f;
    public float tiempoVida = 3f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;

        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Start()
    {
        if (rb != null) rb.velocity = transform.right * velocidad;
        Destroy(gameObject, tiempoVida);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Player")) return;

        var danable = otro.GetComponentInParent<IDanable>();
        if (danable == null) danable = otro.GetComponentInChildren<IDanable>();

        if (danable != null)
        {
            danable.RecibirDano(dano);
            Destroy(gameObject);
            return;
        }

        // Si colisiona con un obstáculo o muro sólido que no sea trigger
        if (!otro.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
