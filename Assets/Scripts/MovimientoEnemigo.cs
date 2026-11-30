using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class MovimientoEnemigo : MonoBehaviour, IDanable
{
    public enum BehaviorMode { Seeking, Wandering, Combined }

    [Header("Configuración")]
    public BehaviorMode mode = BehaviorMode.Combined;
    public Transform goal;
    public float speed = 3f;
    public float maxForce = 12f;
    public float detectionRadius = 6f;
    public float slowRadius = 3f;
    public float stoppingDistance = 0.5f;

    [Header("Wandering")]
    public float wanderDistance = 3f;
    public float wanderRadius = 1.5f;
    public float wanderJitter = 4f;

    [Header("Vida")]
    public float vidaMaxima = 45f;
    public float vida = 45f;

    [Header("Ataque al jugador")]
    public float danoAlJugador = 10f;
    public float cooldownDano = 0.8f;

    [Header("Feedback")]
    public Color colorDano = Color.red;
    public float tiempoFlash = 0.1f;

    [Header("Recompensas (XP)")]
    public GameObject prefabBiomaterial;
    public int xpOtorgada = 10;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Vector2 velocity;
    float wanderAngle;
    float flashTimer;
    float proximoDanoPermitido;
    bool estaMuerto;
    FlockingAgente flocking;

    void Awake()
    {       
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.freezeRotation = true;

        var col = GetComponent<Collider2D>();
        col.isTrigger = false;

        wanderAngle = Random.Range(0f, 360f);
        vida = vidaMaxima;
        flocking = GetComponent<FlockingAgente>();
    }

    void Start()
    {
        if (goal == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) goal = p.transform;
        }
        velocity = Random.insideUnitCircle.normalized * speed;
    }

    void Update()
    {
        if (estaMuerto) return;
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (goal == null) return;

        Vector2 acc = mode switch
        {
            BehaviorMode.Seeking   => SeekArrive(goal.position),
            BehaviorMode.Wandering => Wander(),
            _ => Vector2.Distance(transform.position, goal.position) <= detectionRadius
                 ? SeekArrive(goal.position)
                 : Wander()
        };
        if (flocking != null)
        {
            bool persiguiendo = mode == BehaviorMode.Seeking ||
                (mode == BehaviorMode.Combined &&
                Vector2.Distance(transform.position, goal.position) <= detectionRadius);
            acc += flocking.Calcular(velocity, speed, persiguiendo);
        }

        velocity += acc * Time.deltaTime;
        if (velocity.magnitude > speed) velocity = velocity.normalized * speed;

        if (sr && Mathf.Abs(velocity.x) > 0.01f) sr.flipX = velocity.x < 0f;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            sr.color = Color.Lerp(Color.white, colorDano, flashTimer / tiempoFlash);
        }
    }

    void FixedUpdate()
    {
        rb.velocity = velocity;
    }

    public void RecibirDano(float cantidad)
    {
        if (estaMuerto || cantidad <= 0f) return;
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
        if (estaMuerto) return;
        estaMuerto = true;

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

        velocity = Vector2.zero;
        rb.simulated = false;    
        var flock = GetComponent<FlockingAgente>();
        if (flock != null) flock.enabled = false;   // sin colisión ni movimiento
        sr.color = Color.white;     // quita el tinte rojo del golpe

        var anim = GetComponent<SpriteAnimador>();
        if (anim != null)
        {
            anim.Reproducir("Muerte", true);
            Destroy(gameObject, 0.6f);
        }
        else
        {
            Destroy(gameObject);
        }

        
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player")) return;
        if (Time.time < proximoDanoPermitido) return;

        var vida = col.gameObject.GetComponentInParent<VidaJugador>();
        if (vida == null) vida = col.gameObject.GetComponentInChildren<VidaJugador>();
        if (vida != null)
        {
            vida.RecibirDano(danoAlJugador);
            proximoDanoPermitido = Time.time + cooldownDano;
        }
        else
        {
            Debug.LogWarning("El objeto con Tag Player no tiene VidaJugador adjunto.");
        }
    }

    Vector2 SeekArrive(Vector3 target)
    {
        Vector2 offset = (Vector2)target - (Vector2)transform.position;
        float dist = offset.magnitude;
        if (dist < 0.001f || dist < stoppingDistance) return -velocity;
        float targetSpeed = dist < slowRadius ? speed * (dist / slowRadius) : speed;
        return ClampForce(offset.normalized * targetSpeed - velocity);
    }

    Vector2 Wander()
    {
        wanderAngle += Random.Range(-wanderJitter, wanderJitter) * Time.deltaTime;
        Vector2 forward = velocity.sqrMagnitude > 0.01f ? velocity.normalized : Vector2.right;
        Vector2 circleCenter = (Vector2)transform.position + forward * wanderDistance;
        Vector2 displacement = new Vector2(Mathf.Cos(wanderAngle * Mathf.Deg2Rad),
                                           Mathf.Sin(wanderAngle * Mathf.Deg2Rad)) * wanderRadius;
        Vector2 target = circleCenter + displacement;
        return ClampForce((target - (Vector2)transform.position).normalized * speed - velocity);
    }

    Vector2 ClampForce(Vector2 f) => f.magnitude > maxForce ? f.normalized * maxForce : f;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;    Gizmos.DrawWireSphere(transform.position, slowRadius);
    }
}
