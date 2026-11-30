using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    [Header("Vida")]
    public float vidaMaxima = 100f;
    public float vida = 100f;

    [Header("Defensas y Escudo (HU-12)")]
    public float multiplicadorDefensa = 1f;
    public bool escudoActivo = false;

    void Start()
    {
        vida = vidaMaxima;
        HUDManager.Instancia?.SetVida(vida, vidaMaxima);
    }

    public void RecibirDano(float cantidad)
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (cantidad <= 0f) return;

        if (escudoActivo)
        {
            escudoActivo = false;
            AudioManager.Instancia?.PlayEscudo();
            Debug.Log("[VidaJugador] ¡Impacto absorbido por el escudo energético!");
            return;
        }

        AudioManager.Instancia?.PlayDanoJugador();
        ScreenShake.Instancia?.Sacudir(0.30f);

        float danoReal = cantidad * multiplicadorDefensa;
        vida = Mathf.Max(0f, vida - danoReal);
        HUDManager.Instancia?.SetVida(vida, vidaMaxima);
        HUDManager.Instancia?.MostrarDano();

        if (vida <= 0f)
        {
            GetComponent<AnimadorJugador>()?.ReproducirMuerte();   // NUEVA
            HUDManager.Instancia?.MostrarDanoFatal();
            GameManager.Instancia?.GameOver();
        }
    }

    public void AumentarVidaMaxima(float cantidad, bool curar = true)
    {
        vidaMaxima += cantidad;
        if (curar) vida = Mathf.Min(vidaMaxima, vida + cantidad);
        HUDManager.Instancia?.SetVida(vida, vidaMaxima);
    }

    public void Curar(float cantidad)
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (cantidad <= 0f) return;

        vida = Mathf.Min(vidaMaxima, vida + cantidad);
        HUDManager.Instancia?.SetVida(vida, vidaMaxima);
    }
}
