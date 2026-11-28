using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Componente para cada una de las 3 tarjetas de opción de mejora en la UI (HU-09).
/// </summary>
public class TarjetaMejoraUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text textoTitulo;
    public TMP_Text textoDescripcion;
    public Button botonSeleccionar;

    DatosMejora datosActuales;
    Action<DatosMejora> accionSeleccion;

    void Awake()
    {
        if (botonSeleccionar == null) botonSeleccionar = GetComponent<Button>();
        if (botonSeleccionar != null)
        {
            botonSeleccionar.onClick.AddListener(AlHacerClic);
        }
    }

    public void Configurar(DatosMejora datos, Action<DatosMejora> callback)
    {
        datosActuales = datos;
        accionSeleccion = callback;

        if (textoTitulo != null) textoTitulo.text = datos.titulo;
        if (textoDescripcion != null) textoDescripcion.text = datos.descripcion;
    }

    void AlHacerClic()
    {
        accionSeleccion?.Invoke(datosActuales);
    }
}
