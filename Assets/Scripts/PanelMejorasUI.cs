using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Panel de interfaz que presenta las 3 opciones de mejora cuando el jugador sube de nivel (HU-09).
/// </summary>
public class PanelMejorasUI : MonoBehaviour
{
    [Header("Referencias")]
    public Canvas canvas;
    public GameObject contenedorPrincipal;
    public TarjetaMejoraUI[] tarjetas;

    void Awake()
    {
        if (canvas == null) canvas = GetComponent<Canvas>();
        if (contenedorPrincipal == null && canvas != null) contenedorPrincipal = canvas.gameObject;
        Ocultar();
    }

    public void Mostrar(List<DatosMejora> opciones, Action<DatosMejora> callback)
    {
        if (contenedorPrincipal != null) contenedorPrincipal.SetActive(true);
        if (canvas != null) canvas.enabled = true;

        for (int i = 0; i < tarjetas.Length && i < opciones.Count; i++)
        {
            if (tarjetas[i] != null)
            {
                tarjetas[i].gameObject.SetActive(true);
                tarjetas[i].Configurar(opciones[i], callback);
            }
        }
    }

    public void Ocultar()
    {
        if (canvas != null) canvas.enabled = false;
        if (contenedorPrincipal != null && contenedorPrincipal != gameObject)
            contenedorPrincipal.SetActive(false);
    }
}
