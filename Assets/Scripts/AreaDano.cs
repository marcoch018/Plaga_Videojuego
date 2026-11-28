using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class AreaDano : MonoBehaviour
{
    float dano, intervalo, duracion, proximo;
    readonly HashSet<IDanable> dentro = new HashSet<IDanable>();

    public void Configurar(float d, float i, float dur, float radio)
    {
        dano = d; intervalo = i; duracion = dur;
        var c = GetComponent<CircleCollider2D>();
        c.isTrigger = true; c.radius = 1f;
        transform.localScale = Vector3.one * radio;
        Destroy(gameObject, duracion);
    }

    void Update()
    {
        if (Time.time < proximo) return;
        proximo = Time.time + intervalo;

        // Limpiar referencias destruidas
        dentro.RemoveWhere(item => item == null || (item is Object obj && obj == null));

        var copia = new List<IDanable>(dentro);
        foreach (var e in copia)
        {
            if (e != null && !(e is Object o && o == null))
            {
                e.RecibirDano(dano);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D o)
    {
        if (o.CompareTag("Player")) return;

        var danable = o.GetComponentInParent<IDanable>();
        if (danable == null) danable = o.GetComponentInChildren<IDanable>();

        if (danable != null)
        {
            dentro.Add(danable);
        }
    }

    void OnTriggerExit2D(Collider2D o)
    {
        var danable = o.GetComponentInParent<IDanable>();
        if (danable == null) danable = o.GetComponentInChildren<IDanable>();

        if (danable != null)
        {
            dentro.Remove(danable);
        }
    }
}
