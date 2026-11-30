using UnityEngine;

/// <summary>
/// Sistema de guardado persistente entre partidas para meta-progresión militar (HU-15).
/// Almacena biomaterial recolectado, mejoras de base permanentes y estadísticas en PlayerPrefs.
/// </summary>
public class GuardadoPersistente : MonoBehaviour
{
    public static GuardadoPersistente Instancia;

    const string KeyBiomaterial = "PLAGA_BIOMATERIAL_TOTAL";
    const string KeyMejoraVida = "PLAGA_MEJORA_VIDA";
    const string KeyMejoraDano = "PLAGA_MEJORA_DANO";
    const string KeyMejoraVelocidad = "PLAGA_MEJORA_VEL";
    const string KeyVictorias = "PLAGA_VICTORIAS";

    public int biomaterialTotal { get; private set; }
    public int nivelMejoraVida { get; private set; }
    public int nivelMejoraDano { get; private set; }
    public int nivelMejoraVelocidad { get; private set; }
    public int partidasGanadas { get; private set; }

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
            CargarDatos();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargarEscena;
    }

    void AlCargarEscena(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo)
    {
        AplicarMejorasPermanentes();
    }

    void Start()
    {
        AplicarMejorasPermanentes();
    }

    public void CargarDatos()
    {
        biomaterialTotal = PlayerPrefs.GetInt(KeyBiomaterial, 0);
        nivelMejoraVida = PlayerPrefs.GetInt(KeyMejoraVida, 0);
        nivelMejoraDano = PlayerPrefs.GetInt(KeyMejoraDano, 0);
        nivelMejoraVelocidad = PlayerPrefs.GetInt(KeyMejoraVelocidad, 0);
        partidasGanadas = PlayerPrefs.GetInt(KeyVictorias, 0);
    }

    public void GuardarDatos()
    {
        PlayerPrefs.SetInt(KeyBiomaterial, biomaterialTotal);
        PlayerPrefs.SetInt(KeyMejoraVida, nivelMejoraVida);
        PlayerPrefs.SetInt(KeyMejoraDano, nivelMejoraDano);
        PlayerPrefs.SetInt(KeyMejoraVelocidad, nivelMejoraVelocidad);
        PlayerPrefs.SetInt(KeyVictorias, partidasGanadas);
        PlayerPrefs.Save();
    }

    public void RegistrarPartida(bool victoria)
    {
        if (victoria) partidasGanadas++;
        if (ControladorExperiencia.Instancia != null)
        {
            biomaterialTotal += ControladorExperiencia.Instancia.xpActual;
        }
        GuardarDatos();
    }

    public void AplicarMejorasPermanentes()
    {
        var jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null) return;

        if (nivelMejoraVida > 0)
        {
            var vida = jugador.GetComponentInChildren<VidaJugador>();
            vida?.AumentarVidaMaxima(nivelMejoraVida * 10f, true);
        }

        if (nivelMejoraDano > 0)
        {
            var disparo = jugador.GetComponentInChildren<DisparoJugador>();
            if (disparo != null) disparo.multiplicadorDano += nivelMejoraDano * 0.05f;
        }

        if (nivelMejoraVelocidad > 0)
        {
            var mov = jugador.GetComponentInChildren<MovimientoJugador>();
            if (mov != null) mov.multiplicadorVelocidad += nivelMejoraVelocidad * 0.05f;
        }
    }
}
