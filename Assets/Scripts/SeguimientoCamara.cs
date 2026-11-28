using UnityEngine;

/// <summary>
/// Seguimiento suave de la cámara 2D hacia el soldado con interpolación fluida (Game Feel).
/// </summary>
public class SeguimientoCamara : MonoBehaviour
{
    [Header("Configuración de Seguimiento")]
    public Transform objetivo;
    public float suavizado = 0.12f;
    public Vector3 offset = new Vector3(0, 0, -10f);

    Vector3 velocidad;

    void Start()
    {
        if (objetivo == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) objetivo = p.transform;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) objetivo = p.transform;
            return;
        }

        Vector3 posDeseada = objetivo.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, posDeseada, ref velocidad, suavizado);
    }
}
