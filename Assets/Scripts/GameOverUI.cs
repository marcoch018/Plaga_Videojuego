using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Pantalla de Game Over táctico (HU-05).
/// Despliega opciones de reintento inmediato, volver al Cuartel General (Menú) o salir.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instancia;

    [Header("Referencias")]
    public Canvas canvas;
    public Button btnReintentar;
    public Button btnMenu;
    public Button btnSalir;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        if (canvas == null) canvas = GetComponent<Canvas>();
        if (canvas != null) canvas.enabled = false;

        VincularBotones();
    }

    void VincularBotones()
    {
        if (btnReintentar == null) btnReintentar = BuscarBoton("Btn_Reintentar", "Btn_Reiniciar");
        if (btnMenu == null) btnMenu = BuscarBoton("Btn_Menu", "Btn_Volver", "Btn_Cuartel");
        if (btnSalir == null) btnSalir = BuscarBoton("Btn_Salir");

        if (btnReintentar != null)
        {
            btnReintentar.onClick.RemoveAllListeners();
            btnReintentar.onClick.AddListener(Reiniciar);
        }

        if (btnMenu != null)
        {
            btnMenu.onClick.RemoveAllListeners();
            btnMenu.onClick.AddListener(VolverAlMenu);
        }

        if (btnSalir != null)
        {
            btnSalir.onClick.RemoveAllListeners();
            btnSalir.onClick.AddListener(Salir);
        }

        // Si no existe botón de volver al menú en la UI del canvas, crearlo automáticamente
        if (btnMenu == null && canvas != null)
        {
            CrearBotonMenuDinamico();
        }
    }

    Button BuscarBoton(params string[] nombres)
    {
        var btns = GetComponentsInChildren<Button>(true);
        foreach (var b in btns)
        {
            foreach (var n in nombres)
            {
                if (b.name.Equals(n, System.StringComparison.OrdinalIgnoreCase))
                    return b;
            }
        }
        return null;
    }

    void CrearBotonMenuDinamico()
    {
        var btnBase = GetComponentInChildren<Button>(true);
        if (btnBase == null) return;

        var goBtn = Instantiate(btnBase.gameObject, btnBase.transform.parent);
        goBtn.name = "Btn_Menu";
        var txt = goBtn.GetComponentInChildren<TMP_Text>();
        if (txt != null) txt.text = "VOLVER A LA BASE (MENÚ)";

        var rt = goBtn.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y - 70);

        btnMenu = goBtn.GetComponent<Button>();
        btnMenu.onClick.RemoveAllListeners();
        btnMenu.onClick.AddListener(VolverAlMenu);
    }

    public void Mostrar()
    {
        if (canvas != null) canvas.enabled = true;
        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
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

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
