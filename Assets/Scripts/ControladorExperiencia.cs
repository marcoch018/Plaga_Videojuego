using UnityEngine;

/// <summary>
/// Gestor del sistema de experiencia y progresión de nivel del jugador (HU-08).
/// Comunica el progreso a HUDManager y dispara la selección de mejoras (HU-09).
/// </summary>
public class ControladorExperiencia : MonoBehaviour
{
    public static ControladorExperiencia Instancia;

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
    }

    void Start()
    {
        ActualizarHUD();
    }

    /// <summary>
    /// Suma la cantidad de XP recolectada e incrementa el nivel si supera la meta.
    /// </summary>
    public void SumarXP(int cantidad)
    {
        if (cantidad <= 0) return;
        xpActual += cantidad;

        while (xpActual >= XpParaSiguienteNivel)
        {
            xpActual -= XpParaSiguienteNivel;
            nivelActual++;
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
}
