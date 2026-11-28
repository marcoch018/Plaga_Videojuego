using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Pantalla de Victoria militar cuando se logra la extracción o se vence a La Reina (HU-16).
/// Complementa a GameOverUI.cs.
/// </summary>
public class VictoriaUI : MonoBehaviour
{
    public static VictoriaUI Instancia;

    [Header("Referencias")]
    public Canvas canvas;
    public TMP_Text textoTiempoSobrevivido;
    public TMP_Text textoBajasTotales;
    public TMP_Text textoNivelAlcanzado;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        if (canvas != null) canvas.enabled = false;
    }

    public void Mostrar()
    {
        if (canvas != null) canvas.enabled = true;
        Time.timeScale = 0f;

        if (textoTiempoSobrevivido != null && HUDManager.Instancia != null && HUDManager.Instancia.textoTiempo != null)
        {
            textoTiempoSobrevivido.text = $"TIEMPO SOBREVIVIDO: {HUDManager.Instancia.textoTiempo.text}";
        }

        if (textoBajasTotales != null && HUDManager.Instancia != null && HUDManager.Instancia.textoBajas != null)
        {
            textoBajasTotales.text = $"BAJAS CONFIRMADAS: {HUDManager.Instancia.textoBajas.text}";
        }

        if (textoNivelAlcanzado != null && ControladorExperiencia.Instancia != null)
        {
            textoNivelAlcanzado.text = $"RANGO / NIVEL LOGRADO: {ControladorExperiencia.Instancia.nivelActual}";
        }
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
