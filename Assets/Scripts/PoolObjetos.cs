using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Interfaz opcional para que los objetos reinicien su estado al ser extraídos del pool.
/// </summary>
public interface IObjetoPooleable
{
    void AlObtenerDePool();
    void AlDevolverAPool();
}

/// <summary>
/// Sistema centralizado de Object Pooling para proyectiles, enemigos y orbes de XP (RNF-01).
/// Garantiza un rendimiento sostenido >= 30 FPS al evitar la recolección de basura (GC Alloc).
/// </summary>
public class PoolObjetos : MonoBehaviour
{
    public static PoolObjetos Instancia;

    [System.Serializable]
    public class ConfiguracionPool
    {
        public GameObject prefab;
        public int cantidadInicial = 20;
    }

    [Header("Configuración de Pools Pre-cargados")]
    public List<ConfiguracionPool> poolsIniciales = new List<ConfiguracionPool>();

    readonly Dictionary<GameObject, Queue<GameObject>> poolsPorPrefab = new Dictionary<GameObject, Queue<GameObject>>();
    readonly Dictionary<GameObject, GameObject> prefabPorInstancia = new Dictionary<GameObject, GameObject>();

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        InicializarPools();
    }

    void InicializarPools()
    {
        foreach (var config in poolsIniciales)
        {
            if (config.prefab != null && !poolsPorPrefab.ContainsKey(config.prefab))
            {
                CrearPool(config.prefab, config.cantidadInicial);
            }
        }
    }

    public void CrearPool(GameObject prefab, int cantidad)
    {
        if (prefab == null || poolsPorPrefab.ContainsKey(prefab)) return;

        var cola = new Queue<GameObject>();
        var contenedor = new GameObject($"Pool_{prefab.name}");
        contenedor.transform.SetParent(transform);

        for (int i = 0; i < cantidad; i++)
        {
            var obj = Instantiate(prefab, contenedor.transform);
            obj.SetActive(false);
            cola.Enqueue(obj);
            prefabPorInstancia[obj] = prefab;
        }

        poolsPorPrefab[prefab] = cola;
    }

    public GameObject Obtener(GameObject prefab, Vector3 posicion, Quaternion rotacion)
    {
        if (prefab == null) return null;

        if (!poolsPorPrefab.ContainsKey(prefab))
        {
            CrearPool(prefab, 10);
        }

        var cola = poolsPorPrefab[prefab];
        GameObject obj;

        if (cola.Count > 0)
        {
            obj = cola.Dequeue();
        }
        else
        {
            // Si la cola se agotó, instanciar uno nuevo y vincularlo
            obj = Instantiate(prefab, transform);
            prefabPorInstancia[obj] = prefab;
        }

        obj.transform.position = posicion;
        obj.transform.rotation = rotacion;
        obj.SetActive(true);

        var pooleable = obj.GetComponent<IObjetoPooleable>();
        pooleable?.AlObtenerDePool();

        return obj;
    }

    public void Devolver(GameObject obj)
    {
        if (obj == null) return;

        if (prefabPorInstancia.TryGetValue(obj, out var prefab))
        {
            var pooleable = obj.GetComponent<IObjetoPooleable>();
            pooleable?.AlDevolverAPool();

            obj.SetActive(false);
            obj.transform.SetParent(transform);
            poolsPorPrefab[prefab].Enqueue(obj);
        }
        else
        {
            // Si no pertenecía a un pool registrado, destruir normalmente
            Destroy(obj);
        }
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
