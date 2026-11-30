using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menú de pausa táctico accesible con la tecla ESC durante el combate.
/// </summary>
public class MenuPausaUI : MonoBehaviour
{
    public static MenuPausaUI Instancia;

    [Header("Referencias")]
    public Canvas canvasPausa;
    public string nombreEscenaMenu = "MenuPrincipal";

    bool pausado;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        if (canvasPausa == null) canvasPausa = GetComponent<Canvas>();
        if (canvasPausa != null) canvasPausa.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // No pausar si ya estamos en GameOver o Victoria
            if (GameManager.Instancia != null && GameManager.Instancia.juegoTerminado) return;
            if (VictoriaUI.Instancia != null && VictoriaUI.Instancia.canvas != null && VictoriaUI.Instancia.canvas.enabled) return;

            AlternarPausa();
        }
    }

    public void AlternarPausa()
    {
        pausado = !pausado;
        if (canvasPausa != null) canvasPausa.enabled = pausado;
        Time.timeScale = pausado ? 0f : 1f;
    }

    public void Reanudar()
    {
        pausado = false;
        if (canvasPausa != null) canvasPausa.enabled = false;
        Time.timeScale = 1f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SalirAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
