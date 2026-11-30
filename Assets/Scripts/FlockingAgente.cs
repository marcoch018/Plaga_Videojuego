using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Flocking (Boids) reutilizable para enemigos 2D: Separación + Alineación + Cohesión.
/// No mueve al enemigo: devuelve una "fuerza" que tu script de movimiento suma a la suya.
/// Ponlo en el prefab (Enemigo, EnemigoAvispa, esbirros del jefe...).
/// </summary>
[DisallowMultipleComponent]
public class FlockingAgente : MonoBehaviour
{
    static readonly List<FlockingAgente> todos = new List<FlockingAgente>();

    [Header("Grupo")]
    [Tooltip("Solo se alinea/agrupa con agentes del mismo grupo (0 = arañas, 1 = avispas...). La separación afecta a TODOS.")]
    public int grupoId = 0;

    [Header("Percepción")]
    public float radioVecindad = 3f;
    public float radioSeparacion = 0.9f;
    public int maxVecinos = 8;
    [Tooltip("Cada cuántos segundos se recalcula la lista de vecinos (ahorra CPU).")]
    public float intervaloBusqueda = 0.12f;

    [Header("Pesos")]
    public float pesoSeparacion = 1.5f;
    public float pesoAlineacion = 1.0f;
    public float pesoCohesion = 0.8f;
    public float fuerzaMax = 12f;

    [Header("Al perseguir al jugador")]
    [Tooltip("Multiplica alineación y cohesión mientras persigue (la separación se mantiene). Prioridad: seguridad local > objetivo > estética.")]
    [Range(0f, 1f)] public float factorAlPerseguir = 0.25f;

    public Vector2 Velocidad { get; private set; }

    readonly List<FlockingAgente> vecinos = new List<FlockingAgente>(16);
    Vector2 ultimaPos;
    float proximaBusqueda;

    void OnEnable()
    {
        todos.Add(this);
        ultimaPos = transform.position;
        proximaBusqueda = Time.time + Random.value * intervaloBusqueda; // desincroniza agentes
    }

    void OnDisable()
    {
        todos.Remove(this);
    }

    // Velocidad estimada por desplazamiento: funciona sin importar cómo mueva cada script al enemigo.
    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt < 0.0001f) return;
        Vector2 p = transform.position;
        Velocidad = Vector2.Lerp(Velocidad, (p - ultimaPos) / dt, 0.5f);
        ultimaPos = p;
    }

    void BuscarVecinos()
    {
        vecinos.Clear();
        Vector2 p = transform.position;
        float r2 = radioVecindad * radioVecindad;
        for (int i = 0; i < todos.Count; i++)
        {
            var o = todos[i];
            if (o == this) continue;
            if (((Vector2)o.transform.position - p).sqrMagnitude > r2) continue;
            vecinos.Add(o);
            if (vecinos.Count >= maxVecinos) break;
        }
    }

    /// <param name="velocidadActual">Velocidad actual del enemigo.</param>
    /// <param name="velocidadMax">Velocidad máxima del enemigo.</param>
    /// <param name="persiguiendo">true si está yendo tras el jugador (atenúa alineación/cohesión).</param>
    public Vector2 Calcular(Vector2 velocidadActual, float velocidadMax, bool persiguiendo = false)
    {
        if (Time.time >= proximaBusqueda)
        {
            BuscarVecinos();
            proximaBusqueda = Time.time + intervaloBusqueda;
        }
        if (vecinos.Count == 0) return Vector2.zero;

        Vector2 p = transform.position;
        Vector2 sep = Vector2.zero, velSum = Vector2.zero, centro = Vector2.zero;
        int nSep = 0, nGrupo = 0;
        float rs2 = radioSeparacion * radioSeparacion;

        for (int i = 0; i < vecinos.Count; i++)
        {
            var v = vecinos[i];
            if (v == null) continue;

            Vector2 vp = v.transform.position;
            Vector2 off = p - vp;
            float d2 = off.sqrMagnitude;

            if (d2 < rs2)
            {
                sep += off / Mathf.Max(d2, 0.0001f); // más cerca = más influencia
                nSep++;
            }
            if (v.grupoId == grupoId)
            {
                velSum += v.Velocidad;
                centro += vp;
                nGrupo++;
            }
        }

        Vector2 steer = Vector2.zero;

        if (nSep > 0 && sep.sqrMagnitude > 0.0001f)
            steer += Limitar(sep.normalized * velocidadMax - velocidadActual) * pesoSeparacion;

        if (nGrupo > 0)
        {
            float k = persiguiendo ? factorAlPerseguir : 1f;

            Vector2 vProm = velSum / nGrupo;
            if (vProm.sqrMagnitude > 0.01f)
                steer += Limitar(vProm.normalized * velocidadMax - velocidadActual) * (pesoAlineacion * k);

            Vector2 haciaCentro = centro / nGrupo - p;
            if (haciaCentro.sqrMagnitude > 0.0001f)
                steer += Limitar(haciaCentro.normalized * velocidadMax - velocidadActual) * (pesoCohesion * k);
        }

        return Limitar(steer);
    }

    Vector2 Limitar(Vector2 f) => f.magnitude > fuerzaMax ? f.normalized * fuerzaMax : f;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green; Gizmos.DrawWireSphere(transform.position, radioVecindad);
        Gizmos.color = Color.red;   Gizmos.DrawWireSphere(transform.position, radioSeparacion);
    }
}
