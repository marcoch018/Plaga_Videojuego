using UnityEngine;

public class PuntoDeSpawn : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject prefabEnemigo;
    public float intervaloSpawn = 2f;
    public float tiempoInicial = 1f;

    [Header("Escalado de Oleadas (RF-03: +15% cada 20s)")]
    public bool habilitarEscalado = true;
    public float intervaloMinimo = 0.35f;
    public float tiempoEntreEscalados = 20f;
    public float porcentajeEscalado = 0.15f; // +15% de frecuencia

    float tiempoSiguienteSpawn;
    float tiempoProximoEscalado;
    float intervaloActual;

    void Start()
    {
        intervaloActual = intervaloSpawn;
        tiempoSiguienteSpawn = Time.time + tiempoInicial;
        tiempoProximoEscalado = Time.time + tiempoEntreEscalados;
    }

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (prefabEnemigo == null) return;

        // Escalado progresivo de oleadas cada 20s (+15% cadencia de generación)
        if (habilitarEscalado && Time.time >= tiempoProximoEscalado)
        {
            tiempoProximoEscalado = Time.time + tiempoEntreEscalados;
            intervaloActual = Mathf.Max(intervaloMinimo, intervaloActual / (1f + porcentajeEscalado));
        }

        if (Time.time >= tiempoSiguienteSpawn)
        {
            Spawnear();
            tiempoSiguienteSpawn = Time.time + intervaloActual;
        }
    }

    void Spawnear()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (prefabEnemigo != null)
        {
            Instantiate(prefabEnemigo, transform.position, Quaternion.identity);
        }
    }
}
