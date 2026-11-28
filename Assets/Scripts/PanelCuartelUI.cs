using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Panel de Cuartel General para desbloquear mejoras persistentes permanentes con Biomaterial (HU-15).
/// Vincula automáticamente botones en Awake y actualiza costos en tiempo real.
/// </summary>
public class PanelCuartelUI : MonoBehaviour
{
    [Header("Textos de Niveles")]
    public TMP_Text textoNivelVida;
    public TMP_Text textoNivelDano;
    public TMP_Text textoNivelVelocidad;
    public TMP_Text textoBiomaterial;

    [Header("Botones")]
    public Button btnMejorarVida;
    public Button btnMejorarDano;
    public Button btnMejorarVelocidad;

    const int CostoBaseVida = 100;
    const int CostoBaseDano = 150;
    const int CostoBaseVel = 120;

    void Awake()
    {
        VincularReferencias();
    }

    void VincularReferencias()
    {
        if (btnMejorarVida == null) btnMejorarVida = transform.Find("Btn_Vida")?.GetComponent<Button>();
        if (btnMejorarDano == null) btnMejorarDano = transform.Find("Btn_Dano")?.GetComponent<Button>();
        if (btnMejorarVelocidad == null) btnMejorarVelocidad = transform.Find("Btn_Vel")?.GetComponent<Button>();

        if (btnMejorarVida != null)
        {
            btnMejorarVida.onClick.RemoveAllListeners();
            btnMejorarVida.onClick.AddListener(ComprarMejoraVida);
            if (textoNivelVida == null) textoNivelVida = btnMejorarVida.GetComponentInChildren<TMP_Text>();
        }

        if (btnMejorarDano != null)
        {
            btnMejorarDano.onClick.RemoveAllListeners();
            btnMejorarDano.onClick.AddListener(ComprarMejoraDano);
            if (textoNivelDano == null) textoNivelDano = btnMejorarDano.GetComponentInChildren<TMP_Text>();
        }

        if (btnMejorarVelocidad != null)
        {
            btnMejorarVelocidad.onClick.RemoveAllListeners();
            btnMejorarVelocidad.onClick.AddListener(ComprarMejoraVelocidad);
            if (textoNivelVelocidad == null) textoNivelVelocidad = btnMejorarVelocidad.GetComponentInChildren<TMP_Text>();
        }
    }

    void OnEnable()
    {
        VincularReferencias();
        ActualizarUI();
    }

    public void ComprarMejoraVida()
    {
        var g = GuardadoPersistente.Instancia;
        if (g == null) return;

        int costo = CostoBaseVida * (g.nivelMejoraVida + 1);
        if (g.biomaterialTotal >= costo)
        {
            PlayerPrefs.SetInt("PLAGA_BIOMATERIAL_TOTAL", g.biomaterialTotal - costo);
            PlayerPrefs.SetInt("PLAGA_MEJORA_VIDA", g.nivelMejoraVida + 1);
            PlayerPrefs.Save();
            g.CargarDatos();
            AudioManager.Instancia?.PlayLevelUp();
            ActualizarUI();
        }
    }

    public void ComprarMejoraDano()
    {
        var g = GuardadoPersistente.Instancia;
        if (g == null) return;

        int costo = CostoBaseDano * (g.nivelMejoraDano + 1);
        if (g.biomaterialTotal >= costo)
        {
            PlayerPrefs.SetInt("PLAGA_BIOMATERIAL_TOTAL", g.biomaterialTotal - costo);
            PlayerPrefs.SetInt("PLAGA_MEJORA_DANO", g.nivelMejoraDano + 1);
            PlayerPrefs.Save();
            g.CargarDatos();
            AudioManager.Instancia?.PlayLevelUp();
            ActualizarUI();
        }
    }

    public void ComprarMejoraVelocidad()
    {
        var g = GuardadoPersistente.Instancia;
        if (g == null) return;

        int costo = CostoBaseVel * (g.nivelMejoraVelocidad + 1);
        if (g.biomaterialTotal >= costo)
        {
            PlayerPrefs.SetInt("PLAGA_BIOMATERIAL_TOTAL", g.biomaterialTotal - costo);
            PlayerPrefs.SetInt("PLAGA_MEJORA_VEL", g.nivelMejoraVelocidad + 1);
            PlayerPrefs.Save();
            g.CargarDatos();
            AudioManager.Instancia?.PlayLevelUp();
            ActualizarUI();
        }
    }

    void ActualizarUI()
    {
        var g = GuardadoPersistente.Instancia;
        if (g == null) return;

        g.CargarDatos();

        if (textoBiomaterial != null)
            textoBiomaterial.text = $"BIOMATERIAL DISPONIBLE: {g.biomaterialTotal}";

        int costoVida = CostoBaseVida * (g.nivelMejoraVida + 1);
        int costoDano = CostoBaseDano * (g.nivelMejoraDano + 1);
        int costoVel = CostoBaseVel * (g.nivelMejoraVelocidad + 1);

        if (textoNivelVida != null)
            textoNivelVida.text = $"BLINDAJE (+10 HP)\nNivel: {g.nivelMejoraVida} | Costo: {costoVida}";

        if (textoNivelDano != null)
            textoNivelDano.text = $"POTENCIA BALÍSTICA (+5% Daño)\nNivel: {g.nivelMejoraDano} | Costo: {costoDano}";

        if (textoNivelVelocidad != null)
            textoNivelVelocidad.text = $"AGILIDAD (+5% Velocidad)\nNivel: {g.nivelMejoraVelocidad} | Costo: {costoVel}";

        if (btnMejorarVida != null) btnMejorarVida.interactable = g.biomaterialTotal >= costoVida;
        if (btnMejorarDano != null) btnMejorarDano.interactable = g.biomaterialTotal >= costoDano;
        if (btnMejorarVelocidad != null) btnMejorarVelocidad.interactable = g.biomaterialTotal >= costoVel;
    }
}
