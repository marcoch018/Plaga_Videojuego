using UnityEngine;

/// <summary>
/// Permite al soldado lanzar granadas de fragmentación táctica en área (HU-11).
/// Se activa con clic derecho del ratón o tecla secundaria (G o Espacio).
/// </summary>
public class LanzadorGranadas : MonoBehaviour
{
    [Header("Configuración de Granada")]
    public GameObject prefabGranada;
    public float cooldown = 6f;
    public KeyCode teclaAlternativa = KeyCode.G;

    float proximoLanzamientoPermitido;

    public float CooldownRestante => Mathf.Max(0f, proximoLanzamientoPermitido - Time.time);
    public bool PuedeLanzar => Time.time >= proximoLanzamientoPermitido;

    void Update()
    {
        if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
        if (Time.timeScale <= 0.001f) return;

        // Clic derecho o tecla configurada
        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(teclaAlternativa)) && PuedeLanzar)
        {
            LanzarGranada();
        }
    }

    void LanzarGranada()
    {
        Vector3 raton = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        raton.z = 0f;
        Vector2 direccion = ((Vector2)(raton - transform.position)).normalized;

        if (prefabGranada != null)
        {
            var go = Instantiate(prefabGranada, transform.position, Quaternion.identity);
            var g = go.GetComponent<Granada>();
            if (g != null) g.Lanzar(direccion);
        }
        else
        {
            // Crear granada procedural en caso de que no se haya asignado prefab
            CrearGranadaProcedural(direccion);
        }

        proximoLanzamientoPermitido = Time.time + cooldown;
    }

    void CrearGranadaProcedural(Vector2 dir)
    {
        var go = new GameObject("Granada_Procedural", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(Rigidbody2D), typeof(Granada));
        go.transform.position = transform.position;
        go.transform.localScale = Vector3.one * 0.4f;

        var sr = go.GetComponent<SpriteRenderer>();
        sr.color = new Color(0.2f, 0.45f, 0.2f); // Verde oliva militar

        var g = go.GetComponent<Granada>();
        g.Lanzar(dir);
    }
}
