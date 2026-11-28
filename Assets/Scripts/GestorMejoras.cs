using System;
using System.Collections.Generic;
using UnityEngine;

public enum TipoMejora
{
    Dano,
    VelocidadMovimiento,
    VidaMaxima,
    Alcance,
    Cadencia
}

[System.Serializable]
public class DatosMejora
{
    public TipoMejora tipo;
    public string titulo;
    public string descripcion;
    public float valorPorcentaje;
}

/// <summary>
/// Gestor central de selección y aplicación de mejoras al subir de nivel (HU-09 / RF-04).
/// Pausa el combate (Time.timeScale = 0), selecciona 3 opciones aleatorias y aplica las estadísticas.
/// </summary>
public class GestorMejoras : MonoBehaviour
{
    public static GestorMejoras Instancia;

    [Header("Referencias de Jugador")]
    public DisparoJugador disparoJugador;
    public MovimientoJugador movimientoJugador;
    public VidaJugador vidaJugador;

    [Header("Referencia al Panel de UI")]
    public PanelMejorasUI panelMejorasUI;

    [Header("Valores de incremento por mejora")]
    public float incrementoDanoPct = 0.20f;       // +20%
    public float incrementoVelocidadPct = 0.15f;  // +15%
    public float incrementoVidaMax = 25f;         // +25 HP
    public float incrementoAlcancePct = 0.25f;    // +25%
    public float incrementoCadenciaPct = 0.20f;   // +20%

    bool seleccionActiva;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        BuscarReferenciasJugador();
    }

    void BuscarReferenciasJugador()
    {
        var jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            if (disparoJugador == null) disparoJugador = jugador.GetComponentInChildren<DisparoJugador>();
            if (movimientoJugador == null) movimientoJugador = jugador.GetComponentInChildren<MovimientoJugador>();
            if (vidaJugador == null) vidaJugador = jugador.GetComponentInChildren<VidaJugador>();
        }
    }

    public void NotificarSubidaDeNivel()
    {
        if (seleccionActiva) return;
        PresentarOpciones();
    }

    public void PresentarOpciones()
    {
        BuscarReferenciasJugador();
        seleccionActiva = true;

        // Pausar el juego
        Time.timeScale = 0f;

        // Escoger 3 mejoras aleatorias sin repetir de las 5 disponibles
        List<TipoMejora> tiposDisponibles = new List<TipoMejora>()
        {
            TipoMejora.Dano,
            TipoMejora.VelocidadMovimiento,
            TipoMejora.VidaMaxima,
            TipoMejora.Alcance,
            TipoMejora.Cadencia
        };

        // Mezclar lista (Fisher-Yates)
        for (int i = 0; i < tiposDisponibles.Count; i++)
        {
            int r = UnityEngine.Random.Range(i, tiposDisponibles.Count);
            (tiposDisponibles[i], tiposDisponibles[r]) = (tiposDisponibles[r], tiposDisponibles[i]);
        }

        List<DatosMejora> tresOpciones = new List<DatosMejora>();
        for (int i = 0; i < 3; i++)
        {
            tresOpciones.Add(CrearDatosMejora(tiposDisponibles[i]));
        }

        if (panelMejorasUI != null)
        {
            panelMejorasUI.Mostrar(tresOpciones, SeleccionarMejora);
        }
        else
        {
            Debug.LogWarning("[GestorMejoras] No hay PanelMejorasUI asignado. Aplicando primera opción automáticamente.");
            SeleccionarMejora(tresOpciones[0]);
        }
    }

    DatosMejora CrearDatosMejora(TipoMejora tipo)
    {
        return tipo switch
        {
            TipoMejora.Dano => new DatosMejora
            {
                tipo = tipo,
                titulo = "POTENCIA DE FUEGO",
                descripcion = $"+{Mathf.RoundToInt(incrementoDanoPct * 100)}% de daño en todas las armas.",
                valorPorcentaje = incrementoDanoPct
            },
            TipoMejora.VelocidadMovimiento => new DatosMejora
            {
                tipo = tipo,
                titulo = "AGILIDAD MILITAR",
                descripcion = $"+{Mathf.RoundToInt(incrementoVelocidadPct * 100)}% de velocidad de desplazamiento.",
                valorPorcentaje = incrementoVelocidadPct
            },
            TipoMejora.VidaMaxima => new DatosMejora
            {
                tipo = tipo,
                titulo = "BLINDAJE CORPORAL",
                descripcion = $"+{Mathf.RoundToInt(incrementoVidaMax)} HP de salud máxima y curación instantánea.",
                valorPorcentaje = incrementoVidaMax
            },
            TipoMejora.Alcance => new DatosMejora
            {
                tipo = tipo,
                titulo = "BALÍSTICA AVANZADA",
                descripcion = $"+{Mathf.RoundToInt(incrementoAlcancePct * 100)}% de alcance y duración de proyectiles.",
                valorPorcentaje = incrementoAlcancePct
            },
            TipoMejora.Cadencia => new DatosMejora
            {
                tipo = tipo,
                titulo = "MECANISMO VELOZ",
                descripcion = $"+{Mathf.RoundToInt(incrementoCadenciaPct * 100)}% de cadencia de fuego (disparo más rápido).",
                valorPorcentaje = incrementoCadenciaPct
            },
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public void SeleccionarMejora(DatosMejora mejora)
    {
        AplicarMejora(mejora);
        ControladorExperiencia.Instancia?.ConsumirNivelPendiente();

        if (ControladorExperiencia.Instancia != null && ControladorExperiencia.Instancia.nivelesPendientes > 0)
        {
            // Aún quedan niveles por procesar
            PresentarOpciones();
        }
        else
        {
            // Cerrar panel y reanudar combate
            seleccionActiva = false;
            if (panelMejorasUI != null) panelMejorasUI.Ocultar();
            Time.timeScale = 1f;
        }
    }

    void AplicarMejora(DatosMejora mejora)
    {
        BuscarReferenciasJugador();
        switch (mejora.tipo)
        {
            case TipoMejora.Dano:
                if (disparoJugador != null) disparoJugador.multiplicadorDano += mejora.valorPorcentaje;
                break;
            case TipoMejora.VelocidadMovimiento:
                if (movimientoJugador != null) movimientoJugador.multiplicadorVelocidad += mejora.valorPorcentaje;
                break;
            case TipoMejora.VidaMaxima:
                if (vidaJugador != null) vidaJugador.AumentarVidaMaxima(mejora.valorPorcentaje, true);
                break;
            case TipoMejora.Alcance:
                if (disparoJugador != null) disparoJugador.multiplicadorAlcance += mejora.valorPorcentaje;
                break;
            case TipoMejora.Cadencia:
                if (disparoJugador != null) disparoJugador.multiplicadorCadencia += mejora.valorPorcentaje;
                break;
        }
    }
}
