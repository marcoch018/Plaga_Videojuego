using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestor de progresión de escenarios e historia de la incursión militar (HU-13 / HU-16).
/// Controla la transición de niveles:
///   1. Nivel 1 (Superficie / Base Militar) ->
///   2. Nivel 2 (Colonia / Subterráneo) ->
///   3. Nivel 3 (Cámara de la Reina / Nivel Final)
/// Gestiona briefings tácticos de historia, temporizadores de evacuación y apertura de balizas.
/// </summary>
public class GestorEscenarios : MonoBehaviour
{
    public static GestorEscenarios Instancia;

    [System.Serializable]
    public class EscenarioConfig
    {
        public string nombre = "Base Militar";
        public float duracionSegundos = 90f; // Tiempo de resistencia para abrir evacuación
        public string tituloBriefing = "FASE 1: SUPERFICIE MILITAR";
        [TextArea(2, 4)]
        public string mensajeBriefing = "El perímetro de superficie ha caído bajo el ataque del enjambre. Resiste el asedio hasta desbloquear la compuerta de descenso.";
        [TextArea(2, 4)]
        public string mensajeExtraccion = "¡ESCOTILLA DESBLOQUEADA! Baliza táctica activa en tus coordenadas. ¡Dirígete a la zona de descenso!";
        public GameObject prefabJefeOleada;
        public string siguienteEscena = "Nivel2_Colonia";
        public bool esNivelFinal = false;
    }

    [Header("Configuración de Escenarios")]
    public EscenarioConfig[] escenarios;
    public int indiceEscenarioActual = 0;

    [Header("Extracción Táctica")]
    public bool habilitarExtraccionAutomatica = false;
    public float tiempoParaExtraccion = 9999f;

    float tiempoInicio;
    bool jefeGenerado;
    bool extraccionActivada;
    ZonaExtraccion zonaExtraccionEnEscena;
    EscenarioConfig configActual;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        tiempoInicio = Time.time;
        zonaExtraccionEnEscena = FindObjectOfType<ZonaExtraccion>();

        DeterminarEscenarioActual();
        InicializarFase();
    }

    void DeterminarEscenarioActual()
    {
        string escenaActual = SceneManager.GetActiveScene().name;

        // Si ya hay escenarios configurados manualmente y el índice es válido
        if (escenarios != null && indiceEscenarioActual >= 0 && indiceEscenarioActual < escenarios.Length)
        {
            configActual = escenarios[indiceEscenarioActual];
            return;
        }

        // Detección automática por nombre de escena (Narrativa y Progresión)
        configActual = new EscenarioConfig();

        if (escenaActual.Contains("Nivel1"))
        {
            configActual.nombre = "Superficie de la Base Militar";
            configActual.duracionSegundos = 90f;
            configActual.tituloBriefing = "FASE 1: PERÍMETRO MILITAR";
            configActual.mensajeBriefing = "Infección biológica en superficie. Resiste las oleadas de arañas y avispas hasta que el comando desbloquee la compuerta de descenso a las galerías.";
            configActual.mensajeExtraccion = "¡COMPUERTA SUBTERRÁNEA ABIERTA! Baliza táctica activa. ¡Dirígete al punto de descenso!";
            configActual.siguienteEscena = "Nivel2_Colonia";
            configActual.esNivelFinal = false;
        }
        else if (escenaActual.Contains("Nivel2") || escenaActual.Contains("Colonia"))
        {
            configActual.nombre = "Galerías Subterráneas (Colonia)";
            configActual.duracionSegundos = 120f;
            configActual.tituloBriefing = "FASE 2: LA COLONIA SUBTERRÁNEA";
            configActual.mensajeBriefing = "Has descendido a los nidos subterráneos. La feromona del enjambre es crítica. Sobrevive hasta localizar la brecha hacia la cámara central de la Reina.";
            configActual.mensajeExtraccion = "¡BRECHA AL NIDO CENTRAL LOCALIZADA! Baliza de entrada lista. ¡Entra a la cámara de la Reina!";
            configActual.siguienteEscena = "Nivel3_CamaraReina";
            configActual.esNivelFinal = false;
        }
        else if (escenaActual.Contains("Nivel3") || escenaActual.Contains("CamaraReina") || escenaActual.Contains("Nivel4"))
        {
            configActual.nombre = "Cámara de La Reina Mutante";
            configActual.duracionSegundos = 0f;
            configActual.tituloBriefing = "FASE FINAL: ANIQUILACIÓN BIOLÓGICA";
            configActual.mensajeBriefing = "¡ALERTA MÁXIMA! Contacto visual con La Reina Mutante. Las salidas están bloqueadas por biomasa. ¡DESTRUYE A LA REINA PARA ERRADICAR LA PLAGA!";
            configActual.mensajeExtraccion = "";
            configActual.siguienteEscena = "";
            configActual.esNivelFinal = true;
        }
        else
        {
            configActual.nombre = "Zona de Combate";
            configActual.duracionSegundos = 90f;
            configActual.tituloBriefing = "INCURSIÓN MILITAR";
            configActual.mensajeBriefing = "Sobrevive a las oleadas del enjambre insectoide.";
            configActual.siguienteEscena = "";
            configActual.esNivelFinal = true;
        }
    }

    void InicializarFase()
    {
        // En niveles de progresión (1 y 2), la zona de extracción debe empezar bloqueada
        if (zonaExtraccionEnEscena != null)
        {
            zonaExtraccionEnEscena.siguienteEscena = configActual.siguienteEscena;
            zonaExtraccionEnEscena.esExtraccionFinal = configActual.esNivelFinal;

            if (!configActual.esNivelFinal)
            {
                zonaExtraccionEnEscena.ActivarZona(false);
            }
            else
            {
                // En el nivel final, la Reina al morir concluye la misión
                zonaExtraccionEnEscena.ActivarZona(false);
            }
        }

        // Briefing de historia por transmisión militar
        HUDManager.Instancia?.MostrarTransmision(configActual.tituloBriefing, configActual.mensajeBriefing, 6.5f);
        AudioManager.Instancia?.PlayAlerta();

        if (configActual.esNivelFinal)
        {
            AudioManager.Instancia?.PlayRugidoReina();
        }
    }

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;

        float tiempoTranscurrido = Time.time - tiempoInicio;

        // Lógica de supervivencia y desbloqueo de extracción
        if (!configActual.esNivelFinal)
        {
            float tiempoRestante = Mathf.Max(0f, configActual.duracionSegundos - tiempoTranscurrido);

            if (!extraccionActivada)
            {
                int min = Mathf.FloorToInt(tiempoRestante / 60f);
                int seg = Mathf.FloorToInt(tiempoRestante % 60f);
                HUDManager.Instancia?.SetObjetivoMision($"OBJETIVO: RESISTIR ASEDIO — EXTRACCIÓN EN {min:00}:{seg:00}");

                if (tiempoRestante <= 0f)
                {
                    ActivarPuntoEvacuacion();
                }
            }
            else
            {
                HUDManager.Instancia?.SetObjetivoMision("¡BALIZA DE EXTRACCIÓN ACTIVA! [DIRÍGETE A LA ZONA VERDE]");
            }
        }
        else
        {
            HUDManager.Instancia?.SetObjetivoMision("OBJETIVO PRIORITARIO: ¡ELIMINA A LA REINA MUTANTE!");
        }

        // Spawn de minijefe opcional por configuración
        if (!jefeGenerado && configActual.prefabJefeOleada != null && tiempoTranscurrido >= configActual.duracionSegundos * 0.7f)
        {
            SpawnearJefe(configActual.prefabJefeOleada);
            jefeGenerado = true;
        }

        // Extracción automática alternativa solo si fue explícitamente activada
        if (habilitarExtraccionAutomatica && tiempoTranscurrido >= tiempoParaExtraccion)
        {
            LograrExtraccion();
        }
    }

    void ActivarPuntoEvacuacion()
    {
        extraccionActivada = true;

        if (zonaExtraccionEnEscena != null)
        {
            zonaExtraccionEnEscena.ActivarZona(true);
        }

        HUDManager.Instancia?.MostrarTransmision("¡EXTRACCIÓN TÁCTICA ACTIVA!", configActual.mensajeExtraccion, 7f);
        AudioManager.Instancia?.PlayAlerta();
        ScreenShake.Instancia?.Sacudir(0.40f);

        Debug.Log("[GestorEscenarios] ¡Tiempo de fase cumplido! Baliza de evacuación táctica abierta.");
    }

    void SpawnearJefe(GameObject prefabJefe)
    {
        var jugador = GameObject.FindGameObjectWithTag("Player");
        Vector3 posSpawn = jugador != null ? jugador.transform.position + Vector3.up * 8f : Vector3.zero;
        Instantiate(prefabJefe, posSpawn, Quaternion.identity);
        AudioManager.Instancia?.PlayAlerta();
        Debug.Log("[GestorEscenarios] ¡ALERTA! Amenaza alfa ha ingresado al combate.");
    }

    public void CargarEscenario(string nombreEscena)
    {
        Debug.Log($"[GestorEscenarios] Desplegando soldado a siguiente escenario: {nombreEscena}");
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    public void AvanzarEscenario()
    {
        indiceEscenarioActual++;
        if (escenarios != null && indiceEscenarioActual < escenarios.Length)
        {
            var siguiente = escenarios[indiceEscenarioActual];
            if (!string.IsNullOrEmpty(siguiente.siguienteEscena))
            {
                CargarEscenario(siguiente.siguienteEscena);
                return;
            }
        }
        LograrExtraccion();
    }

    public void LograrExtraccion()
    {
        Debug.Log("[GestorEscenarios] ¡Extracción táctica exitosa y confirmada!");
        GuardadoPersistente.Instancia?.RegistrarPartida(true);
        VictoriaUI.Instancia?.Mostrar();
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
