using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestor de progresión de escenarios (HU-13: Base Militar -> Zona Natural / Colonia).
/// Controla el tiempo de supervivencia por fase, aparición del Jefe o cambio de mapa.
/// </summary>
public class GestorEscenarios : MonoBehaviour
{
    public static GestorEscenarios Instancia;

    [System.Serializable]
    public class EscenarioConfig
    {
        public string nombre = "Base Militar";
        public float duracionSegundos = 180f; // 3 minutos
        public GameObject prefabJefeOleada;
        public string siguienteEscena = "";
    }

    [Header("Configuración de Escenarios")]
    public EscenarioConfig[] escenarios;
    public int indiceEscenarioActual = 0;

    [Header("Extracción Táctica")]
    public bool habilitarExtraccionAutomatica = true;
    public float tiempoParaExtraccion = 300f; // 5 min para victoria por extracción

    float tiempoInicio;
    bool jefeGenerado;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        tiempoInicio = Time.time;
    }

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;

        float tiempoTranscurrido = Time.time - tiempoInicio;

        // Verificar generación de jefe según escenario
        if (escenarios != null && indiceEscenarioActual < escenarios.Length)
        {
            var actual = escenarios[indiceEscenarioActual];
            if (!jefeGenerado && actual.prefabJefeOleada != null && tiempoTranscurrido >= actual.duracionSegundos)
            {
                SpawnearJefe(actual.prefabJefeOleada);
                jefeGenerado = true;
            }
        }

        // Condición alternativa: Extracción exitosa al llegar al tiempo límite
        if (habilitarExtraccionAutomatica && tiempoTranscurrido >= tiempoParaExtraccion)
        {
            LograrExtraccion();
        }
    }

    void SpawnearJefe(GameObject prefabJefe)
    {
        var jugador = GameObject.FindGameObjectWithTag("Player");
        Vector3 posSpawn = jugador != null ? jugador.transform.position + Vector3.up * 8f : Vector3.zero;
        Instantiate(prefabJefe, posSpawn, Quaternion.identity);
        Debug.Log("[GestorEscenarios] ¡ALERTA! El jefe de la zona ha ingresado al combate.");
    }

    public void CargarEscenario(string nombreEscena)
    {
        Debug.Log($"[GestorEscenarios] Avanzando al siguiente escenario: {nombreEscena}");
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
        Debug.Log("[GestorEscenarios] ¡Extracción táctica exitosa!");
        GuardadoPersistente.Instancia?.RegistrarPartida(true);
        VictoriaUI.Instancia?.Mostrar();
    }
}
