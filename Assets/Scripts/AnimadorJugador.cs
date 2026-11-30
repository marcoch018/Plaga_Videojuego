using UnityEngine;

/// <summary>
/// Elige el clip del SpriteAnimador según el movimiento del jugador.
/// Clips esperados: Idle, Caminar, CaminarArriba, IdleArriba, Muerte.
/// El volteo izquierda/derecha lo sigue haciendo DisparoJugador (srJugador.flipX).
/// </summary>
[RequireComponent(typeof(SpriteAnimador), typeof(Rigidbody2D))]
public class AnimadorJugador : MonoBehaviour
{
    public float umbralMovimiento = 0.2f;

    SpriteAnimador anim;
    Rigidbody2D rb;
    bool mirandoArriba;
    bool muerto;

    void Awake()
    {
        anim = GetComponent<SpriteAnimador>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (muerto) return;

        Vector2 v = rb.velocity;
        bool moviendose = v.sqrMagnitude > umbralMovimiento * umbralMovimiento;

        // Si se mueve, recordamos si va hacia arriba (de espaldas) o no.
        if (moviendose) mirandoArriba = v.y > 0.1f && v.y >= Mathf.Abs(v.x);

        string clip = moviendose
            ? (mirandoArriba ? "CaminarArriba" : "Caminar")
            : (mirandoArriba ? "IdleArriba" : "Idle");
        anim.Reproducir(clip);
    }

    /// <summary>Llamar desde VidaJugador justo antes de GameManager.GameOver().</summary>
    public void ReproducirMuerte()
    {
        if (muerto) return;
        muerto = true;
        anim.Reproducir("Muerte", true);
    }
}
