using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controlador robusto de la escena de Menú Principal (HU-15).
/// Vincula automáticamente botones y textos en Awake/Start sin depender de eventos serializados frágiles.
/// </summary>
public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text textoBiomaterialTotal;
    public TMP_Text textoVictorias;
    public GameObject panelCuartel;
    public string nombrePrimeraEscena = "Nivel1";

    [Header("Botones Principales")]
    public Button btnJugar;
    public Button btnCuartel;
    public Button btnSalir;
    public Button btnCerrarCuartel;

    void Awake()
    {
        VincularReferencias();
    }

    void Start()
    {
        ActualizarEstadisticas();
    }

    void VincularReferencias()
    {
        if (btnJugar == null) btnJugar = BuscarBoton("Btn_Jugar");
        if (btnCuartel == null) btnCuartel = BuscarBoton("Btn_Cuartel");
        if (btnSalir == null) btnSalir = BuscarBoton("Btn_Salir");

        if (panelCuartel == null)
        {
            var p = transform.Find("PanelCuartel");
            if (p != null) panelCuartel = p.gameObject;
        }

        if (panelCuartel != null && btnCerrarCuartel == null)
        {
            var btnC = panelCuartel.transform.Find("Btn_Cerrar");
            if (btnC != null) btnCerrarCuartel = btnC.GetComponent<Button>();
        }

        if (textoBiomaterialTotal == null)
        {
            var t = transform.Find("TxtBio");
            if (t != null) textoBiomaterialTotal = t.GetComponent<TMP_Text>();
        }

        if (btnJugar != null)
        {
            btnJugar.onClick.RemoveAllListeners();
            btnJugar.onClick.AddListener(IniciarIncursion);
        }

        if (btnCuartel != null)
        {
            btnCuartel.onClick.RemoveAllListeners();
            btnCuartel.onClick.AddListener(AbrirCuartel);
        }

        if (btnSalir != null)
        {
            btnSalir.onClick.RemoveAllListeners();
            btnSalir.onClick.AddListener(SalirDelJuego);
        }

        if (btnCerrarCuartel != null)
        {
            btnCerrarCuartel.onClick.RemoveAllListeners();
            btnCerrarCuartel.onClick.AddListener(CerrarCuartel);
        }
    }

    Button BuscarBoton(string nombre)
    {
        var t = transform.Find(nombre);
        if (t != null) return t.GetComponent<Button>();
        var btns = GetComponentsInChildren<Button>(true);
        foreach (var b in btns)
        {
            if (b.name == nombre) return b;
        }
        return null;
    }

    public void ActualizarEstadisticas()
    {
        if (GuardadoPersistente.Instancia == null)
        {
            var gp = FindObjectOfType<GuardadoPersistente>();
            if (gp == null)
            {
                var go = new GameObject("GuardadoPersistente", typeof(GuardadoPersistente));
            }
        }

        if (GuardadoPersistente.Instancia != null)
        {
            GuardadoPersistente.Instancia.CargarDatos();
            if (textoBiomaterialTotal != null)
                textoBiomaterialTotal.text = $"BIOMATERIAL DISPONIBLE: {GuardadoPersistente.Instancia.biomaterialTotal}";
            if (textoVictorias != null)
                textoVictorias.text = $"OPERACIONES EXITOSAS: {GuardadoPersistente.Instancia.partidasGanadas}";
        }
    }

    public void IniciarIncursion()
    {
        ControladorExperiencia.ResetearProgresoSesion();
        GestorMejoras.ResetearProgresoSesion();
        Debug.Log("[MenuPrincipal] Desplegando soldado a la zona de combate: " + nombrePrimeraEscena);
        AudioManager.Instancia?.PlayDisparo(0);
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombrePrimeraEscena);
    }

    public void AbrirCuartel()
    {
        AudioManager.Instancia?.PlayXP();
        if (panelCuartel != null) panelCuartel.SetActive(true);
    }

    public void CerrarCuartel()
    {
        AudioManager.Instancia?.PlayDisparo(0);
        if (panelCuartel != null) panelCuartel.SetActive(false);
        ActualizarEstadisticas();
    }

    public void SalirDelJuego()
    {
        Debug.Log("[MenuPrincipal] Saliendo del juego...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
