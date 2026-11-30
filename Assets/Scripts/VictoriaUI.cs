using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Pantalla de Victoria militar cuando se logra la extracción o se vence a La Reina (HU-16).
/// Incluye el epílogo de la historia, desglose completo de estadísticas militares
/// y opciones para regresar al Cuartel General (Menú Principal) o reiniciar la campaña.
/// </summary>
public class VictoriaUI : MonoBehaviour
{
    public static VictoriaUI Instancia;

    [Header("Referencias Principales")]
    public Canvas canvas;
    public TMP_Text textoTitulo;
    public TMP_Text textoEpilogo;
    public TMP_Text textoTiempoSobrevivido;
    public TMP_Text textoBajasTotales;
    public TMP_Text textoNivelAlcanzado;
    public TMP_Text textoBiomaterialTotal;

    [Header("Botones")]
    public Button btnMenu;
    public Button btnReiniciar;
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
        if (btnMenu == null) btnMenu = BuscarBoton("Btn_Menu", "Btn_Volver", "Btn_Cuartel");
        if (btnReiniciar == null) btnReiniciar = BuscarBoton("Btn_Reiniciar", "Btn_Reintentar", "Btn_Repetir");
        if (btnSalir == null) btnSalir = BuscarBoton("Btn_Salir");

        if (btnMenu != null)
        {
            btnMenu.onClick.RemoveAllListeners();
            btnMenu.onClick.AddListener(VolverAlMenu);
        }

        if (btnReiniciar != null)
        {
            btnReiniciar.onClick.RemoveAllListeners();
            btnReiniciar.onClick.AddListener(ReiniciarCampana);
        }

        if (btnSalir != null)
        {
            btnSalir.onClick.RemoveAllListeners();
            btnSalir.onClick.AddListener(Salir);
        }

        // Si no existe botón de volver al menú, crearlo dinámicamente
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

    public void Mostrar()
    {
        MostrarVentana(
            "¡EXTRACCIÓN TÁCTICA EXITOSA!",
            "Has sobrevivido a las oleadas del sector y asegurado la evacuación táctica con éxito.\nMuestras de biomaterial recuperadas para la base militar."
        );
    }

    public void MostrarVictoriaFinal()
    {
        MostrarVentana(
            "¡AMENAZA BIOLÓGICA ERRADICADA!",
            "La Reina Mutante ha sido destruida en el nido central.\nSin su liderazgo psíquico, el enjambre se dispersa y la plaga ha sido erradicada.\n\nEl equipo de extracción aérea te ha evacuado con honores militares.\n¡La humanidad está a salvo gracias a tu valentía, soldado!"
        );
    }

    void MostrarVentana(string titulo, string epilogo)
    {
        if (canvas != null) canvas.enabled = true;
        Time.timeScale = 0f;

        if (textoTitulo != null) textoTitulo.text = titulo;
        if (textoEpilogo != null) textoEpilogo.text = epilogo;

        if (textoTiempoSobrevivido != null && HUDManager.Instancia != null && HUDManager.Instancia.textoTiempo != null)
        {
            textoTiempoSobrevivido.text = $"TIEMPO EN COMBATE: {HUDManager.Instancia.textoTiempo.text}";
        }

        if (textoBajasTotales != null && HUDManager.Instancia != null && HUDManager.Instancia.textoBajas != null)
        {
            textoBajasTotales.text = $"BAJAS CONFIRMADAS: {HUDManager.Instancia.textoBajas.text}";
        }

        if (textoNivelAlcanzado != null && ControladorExperiencia.Instancia != null)
        {
            textoNivelAlcanzado.text = $"RANGO MILITAR: NIVEL {ControladorExperiencia.Instancia.nivelActual}";
        }

        if (textoBiomaterialTotal != null && GuardadoPersistente.Instancia != null)
        {
            textoBiomaterialTotal.text = $"BIOMATERIAL RECUPERADO: +{ControladorExperiencia.Instancia?.xpActual ?? 0} (TOTAL: {GuardadoPersistente.Instancia.biomaterialTotal})";
        }

        AsegurarTextoEpilogoSiFalta(epilogo);
    }

    void AsegurarTextoEpilogoSiFalta(string contenido)
    {
        if (textoEpilogo == null && canvas != null)
        {
            var panel = canvas.transform.Find("PanelCentral") ?? canvas.transform.Find("Contenedor") ?? canvas.transform;
            var go = new GameObject("TxtEpilogoHistoria", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(panel, false);
            go.transform.SetSiblingIndex(2);

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, 110);
            rt.sizeDelta = new Vector2(900, 130);

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = 18;
            tmp.fontStyle = FontStyles.Normal;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.85f, 0.95f, 0.85f, 1f);
            tmp.enableWordWrapping = true;
            tmp.text = contenido;
            textoEpilogo = tmp;
        }
    }

    void CrearBotonMenuDinamico()
    {
        var panel = canvas.transform.Find("PanelCentral") ?? canvas.transform.Find("Contenedor") ?? canvas.transform;
        var btnBase = panel.GetComponentInChildren<Button>();
        if (btnBase == null) return;

        var goBtn = Instantiate(btnBase.gameObject, panel);
        goBtn.name = "Btn_Menu";
        var txt = goBtn.GetComponentInChildren<TMP_Text>();
        if (txt != null) txt.text = "VOLVER AL CUARTEL (MENÚ)";

        var rt = goBtn.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(0, -220);

        btnMenu = goBtn.GetComponent<Button>();
        btnMenu.onClick.RemoveAllListeners();
        btnMenu.onClick.AddListener(VolverAlMenu);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void ReiniciarCampana()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel1");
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

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
