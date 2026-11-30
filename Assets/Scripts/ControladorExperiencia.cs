using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestor del sistema de experiencia y progresión de nivel del jugador (HU-08).
/// Comunica el progreso a HUDManager y dispara la selección de mejoras (HU-09).
/// Preserva el nivel y experiencia de la incursión a lo largo de las transiciones de escenario (Nivel 1 -> 2 -> 3).
/// </summary>
public class ControladorExperiencia : MonoBehaviour
{
    public static ControladorExperiencia Instancia;

    // Estado estático de la sesión / incursión militar actual
    public static int nivelSesion = 1;
    public static int xpSesion = 0;

    [Header("Configuración de Nivel y XP")]
    public int nivelActual = 1;
    public int xpActual = 0;
    public int xpBasePorNivel = 50;
    public float factorEscaladoXP = 1.35f;

    [Header("Niveles pendientes por procesar")]
    public int nivelesPendientes = 0;

    public int XpParaSiguienteNivel => Mathf.RoundToInt(xpBasePorNivel * Mathf.Pow(factorEscaladoXP, Mathf.Max(0, nivelActual - 1)));

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        // Si es el primer nivel y no hay sesión previa, iniciar en 1
        string escena = SceneManager.GetActiveScene().name;
        if (escena.Equals("Nivel1", System.StringComparison.OrdinalIgnoreCase))
        {
            // Solo resetear si no viene de una transición interna
        }
        else
        {
            nivelActual = Mathf.Max(1, nivelSesion);
            xpActual = Mathf.Max(0, xpSesion);
        }
    }

    void Start()
    {
        ActualizarHUD();
    }

    public static void ResetearProgresoSesion()
    {
        nivelSesion = 1;
        xpSesion = 0;
    }

    /// <summary>
    /// Suma la cantidad de XP recolectada e incrementa el nivel si supera la meta.
    /// </summary>
    public void SumarXP(int cantidad)
    {
        if (cantidad <= 0) return;
        xpActual += cantidad;
        xpSesion = xpActual;

        while (xpActual >= XpParaSiguienteNivel)
        {
            xpActual -= XpParaSiguienteNivel;
            nivelActual++;
            nivelSesion = nivelActual;
            xpSesion = xpActual;
            nivelesPendientes++;
            SubirDeNivel();
        }

        ActualizarHUD();
    }

    void SubirDeNivel()
    {
        Debug.Log($"[ControladorExperiencia] ¡SUBIDA DE NIVEL! Nivel alcanzado: {nivelActual}");
        AudioManager.Instancia?.PlayLevelUp();
        GestorMejoras.Instancia?.NotificarSubidaDeNivel();
    }

    public void ConsumirNivelPendiente()
    {
        if (nivelesPendientes > 0) nivelesPendientes--;
        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        int meta = XpParaSiguienteNivel;
        float pct = meta > 0 ? (float)xpActual / meta : 0f;
        HUDManager.Instancia?.SetXP(pct);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
