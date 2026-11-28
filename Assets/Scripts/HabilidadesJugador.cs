using UnityEngine;

/// <summary>
/// Habilidades especiales del soldado: curación pasiva y escudo energético táctico (HU-12).
/// </summary>
public class HabilidadesJugador : MonoBehaviour
{
    [Header("Curación Pasiva (Regeneración)")]
    public bool habilitarCuracionPasiva = true;
    public float curacionPorSegundo = 1f;
    public float intervaloCuracion = 1f;

    [Header("Escudo Energético Activo")]
    public bool habilitarEscudo = true;
    public KeyCode teclaEscudo = KeyCode.E;
    public float cooldownEscudo = 15f;
    public float duracionEscudo = 5f;
    public GameObject efectoVisualEscudo;

    VidaJugador vidaJugador;
    float tiempoProximaCuracion;
    float tiempoProximoEscudo;
    float tiempoFinEscudo;

    void Start()
    {
        vidaJugador = GetComponent<VidaJugador>();
        if (vidaJugador == null) vidaJugador = GetComponentInChildren<VidaJugador>();
    }

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (Time.timeScale <= 0.001f) return;

        // Curación pasiva
        if (habilitarCuracionPasiva && Time.time >= tiempoProximaCuracion)
        {
            tiempoProximaCuracion = Time.time + intervaloCuracion;
            if (vidaJugador != null) vidaJugador.Curar(curacionPorSegundo * intervaloCuracion);
        }

        // Activación de Escudo
        if (habilitarEscudo && Input.GetKeyDown(teclaEscudo) && Time.time >= tiempoProximoEscudo)
        {
            ActivarEscudo();
        }

        // Desactivación por tiempo
        if (vidaJugador != null && vidaJugador.escudoActivo && Time.time >= tiempoFinEscudo)
        {
            DesactivarEscudo();
        }
    }

    public void ActivarEscudo()
    {
        if (vidaJugador == null) return;
        vidaJugador.escudoActivo = true;
        tiempoProximoEscudo = Time.time + cooldownEscudo;
        tiempoFinEscudo = Time.time + duracionEscudo;

        if (efectoVisualEscudo != null) efectoVisualEscudo.SetActive(true);
        Debug.Log("[HabilidadesJugador] Escudo táctico activado.");
    }

    public void DesactivarEscudo()
    {
        if (vidaJugador != null) vidaJugador.escudoActivo = false;
        if (efectoVisualEscudo != null) efectoVisualEscudo.SetActive(false);
    }
}
