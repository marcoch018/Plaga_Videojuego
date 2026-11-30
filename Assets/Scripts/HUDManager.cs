using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instancia;

    [Header("Referencias UI")]
    public TMP_Text textoVida;
    public TMP_Text textoVidaMax;
    public TMP_Text textoBajas;
    public TMP_Text textoTiempo;
    public TMP_Text textoArma;
    public TMP_Text textoMunicion;
    public Image barraVida;
    public Image barraVidaSuave;
    public Image barraXP;
    public Image indicadorDano;
    public Image iconoArma;

    [Header("Objetivos y Transmisión de Historia")]
    public TMP_Text textoObjetivoMision;
    public GameObject bannerTransmision;
    public TMP_Text textoTransmisionTitulo;
    public TMP_Text textoTransmisionCuerpo;
    Coroutine corutinaTransmision;

    [Header("Colores de Vida")]
    public Color colorVidaAlta  = new Color(0.55f, 0.80f, 0.35f);
    public Color colorVidaMedia = new Color(0.95f, 0.72f, 0.20f);
    public Color colorVidaBaja  = new Color(0.85f, 0.20f, 0.15f);

    float vidaMaxima = 100f;
    float vidaActual = 100f;
    int bajas;
    string armaActual = "PISTOLA";
    float tiempoInicio;
    float vidaMostrada = 100f;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Start()
    {
        tiempoInicio = Time.time;
        vidaMostrada = vidaActual;
        SetVida(vidaActual, vidaMaxima);
        AddBaja(0);
        SetArma(armaActual);
        SetMunicion(30, 30);
    }

    void Update()
    {
        float t = Time.time - tiempoInicio;
        if (textoTiempo)
            textoTiempo.text = $"{Mathf.FloorToInt(t / 60f):00}:{Mathf.FloorToInt(t % 60f):00}";

        if (barraVidaSuave)
        {
            vidaMostrada = Mathf.Lerp(vidaMostrada, vidaActual, Time.deltaTime * 4f);
            float pctSuave = vidaMaxima > 0f ? vidaMostrada / vidaMaxima : 0f;
            barraVidaSuave.fillAmount = pctSuave;
        }
    }

    public void SetVida(float actual, float maxima = -1f)
    {
        if (this == null) return;
        vidaActual = Mathf.Max(0f, actual);
        if (maxima > 0f) vidaMaxima = maxima;

        float pct = vidaMaxima > 0f ? vidaActual / vidaMaxima : 0f;
        Color c = pct > 0.6f ? colorVidaAlta : pct > 0.3f ? colorVidaMedia : colorVidaBaja;

        if (textoVida)    textoVida.text = $"{Mathf.CeilToInt(vidaActual):000}";
        if (textoVidaMax) textoVidaMax.text = $"/ {Mathf.CeilToInt(vidaMaxima):000}";

        if (barraVida)
        {
            barraVida.fillAmount = pct;
            barraVida.color = c;
        }
    }

    public void AddBaja(int cantidad = 1)
    {
        if (this == null) return;
        bajas += cantidad;
        if (textoBajas) textoBajas.text = $"{bajas:000}";
    }

    public void SetArma(string nombre)
    {
        if (this == null) return;
        armaActual = nombre.ToUpper();
        if (textoArma) textoArma.text = armaActual;
    }

    public void SetIconoArma(Sprite sprite)
    {
        if (this == null) return;
        if (iconoArma != null)
        {
            iconoArma.sprite = sprite;
            iconoArma.enabled = sprite != null;
        }
    }

    public void SetMunicion(int actual, int maxima)
    {
        if (this == null) return;
        if (textoMunicion) textoMunicion.text = $"{actual:00} <size=60%>/ {maxima:00}</size>";
    }

    public void SetXP(float pct)
    {
        if (this == null) return;
        if (barraXP) barraXP.fillAmount = Mathf.Clamp01(pct);
    }

    public void MostrarDano()
    {
        if (this == null || indicadorDano == null) return;
        StopAllCoroutines();
        StartCoroutine(FadeVineta(0.35f, 0.25f));
    }

    public void MostrarDanoFatal()
    {
        if (this == null || indicadorDano == null) return;
        StopAllCoroutines();
        StartCoroutine(FadeVineta(0.6f, 0.6f));
    }

    System.Collections.IEnumerator FadeVineta(float alphaMax, float duracion)
    {
        float t = 0f;
        Color c = indicadorDano.color;
        while (t < duracion)
        {
            if (this == null || indicadorDano == null) yield break;
            t += Time.deltaTime;
            c.a = Mathf.Lerp(alphaMax, 0f, t / duracion);
            indicadorDano.color = c;
            yield return null;
        }
        if (indicadorDano != null)
        {
            c.a = 0f;
            indicadorDano.color = c;
        }
    }

    [Header("Armas UI")]
    public TMP_Text[] textosArmas;
    public Image[] fondosArmas;

    [Header("Colores de arma")]
    public Color colorArmaActiva   = new Color(0.55f, 0.80f, 0.35f);
    public Color colorArmaInactiva = new Color(0.55f, 0.58f, 0.52f);
    public Color colorFondoActivo  = new Color(0.05f, 0.15f, 0.05f, 0.9f);
    public Color colorFondoInactivo= new Color(0.05f, 0.08f, 0.05f, 0.5f);

    public void SetArmaActiva(int index)
    {
        if (this == null || textosArmas == null) return;
        for (int i = 0; i < textosArmas.Length; i++)
        {
            bool activa = i == index;
            if (textosArmas[i] != null)
                textosArmas[i].color = activa ? colorArmaActiva : colorArmaInactiva;
            if (fondosArmas != null && i < fondosArmas.Length && fondosArmas[i] != null)
                fondosArmas[i].color = activa ? colorFondoActivo : colorFondoInactivo;
        }
    }

    // --- SISTEMA DE OBJETIVOS Y TRANSMISIONES MILITARES (HISTORIA) ---

    public void SetObjetivoMision(string texto)
    {
        if (this == null) return;
        if (textoObjetivoMision == null) CrearTextoObjetivo();
        if (textoObjetivoMision != null) textoObjetivoMision.text = texto;
    }

    public void MostrarTransmision(string titulo, string mensaje, float duracion = 6f)
    {
        if (this == null) return;
        if (bannerTransmision == null) CrearBannerTransmision();
        if (bannerTransmision != null)
        {
            if (corutinaTransmision != null) StopCoroutine(corutinaTransmision);
            corutinaTransmision = StartCoroutine(RutinaTransmision(titulo, mensaje, duracion));
        }
    }

    System.Collections.IEnumerator RutinaTransmision(string titulo, string mensaje, float duracion)
    {
        if (textoTransmisionTitulo != null) textoTransmisionTitulo.text = $"[COMM-LINK] {titulo.ToUpper()}";
        if (textoTransmisionCuerpo != null) textoTransmisionCuerpo.text = mensaje;
        bannerTransmision.SetActive(true);

        var cg = bannerTransmision.GetComponent<CanvasGroup>();
        if (cg == null) cg = bannerTransmision.AddComponent<CanvasGroup>();

        float t = 0f;
        while (t < 0.35f)
        {
            if (this == null || bannerTransmision == null) yield break;
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Clamp01(t / 0.35f);
            yield return null;
        }
        cg.alpha = 1f;

        yield return new WaitForSecondsRealtime(duracion);

        t = 0f;
        while (t < 0.5f)
        {
            if (this == null || bannerTransmision == null) yield break;
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Clamp01(1f - (t / 0.5f));
            yield return null;
        }
        if (bannerTransmision != null)
        {
            cg.alpha = 0f;
            bannerTransmision.SetActive(false);
        }
    }

    void CrearTextoObjetivo()
    {
        if (this == null) return;
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        var go = new GameObject("TxtObjetivoMision", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -42);
        rt.sizeDelta = new Vector2(800, 32);

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 17;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.95f, 0.85f, 0.45f, 1f);
        if (textoTiempo != null) tmp.font = textoTiempo.font;

        textoObjetivoMision = tmp;
    }

    void CrearBannerTransmision()
    {
        if (this == null) return;
        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        var panel = new GameObject("BannerTransmision", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        panel.transform.SetParent(canvas.transform, false);

        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -90);
        rt.sizeDelta = new Vector2(740, 95);

        var img = panel.GetComponent<Image>();
        img.color = new Color(0.04f, 0.08f, 0.05f, 0.94f);

        // Borde superior acentuado
        var borde = new GameObject("BordeTop", typeof(RectTransform), typeof(Image));
        borde.transform.SetParent(panel.transform, false);
        var rtBorde = borde.GetComponent<RectTransform>();
        rtBorde.anchorMin = new Vector2(0, 1);
        rtBorde.anchorMax = new Vector2(1, 1);
        rtBorde.pivot = new Vector2(0.5f, 1);
        rtBorde.sizeDelta = new Vector2(0, 3);
        borde.GetComponent<Image>().color = new Color(0.3f, 0.9f, 0.4f, 1f);

        // Título de la transmisión
        var goTit = new GameObject("TituloTransmision", typeof(RectTransform), typeof(TextMeshProUGUI));
        goTit.transform.SetParent(panel.transform, false);
        var rtTit = goTit.GetComponent<RectTransform>();
        rtTit.anchorMin = new Vector2(0, 1);
        rtTit.anchorMax = new Vector2(1, 1);
        rtTit.pivot = new Vector2(0.5f, 1);
        rtTit.anchoredPosition = new Vector2(0, -8);
        rtTit.sizeDelta = new Vector2(700, 24);
        var tmpTit = goTit.GetComponent<TextMeshProUGUI>();
        tmpTit.fontSize = 15;
        tmpTit.fontStyle = FontStyles.Bold;
        tmpTit.color = new Color(0.3f, 0.95f, 0.45f);
        if (textoTiempo != null) tmpTit.font = textoTiempo.font;

        // Cuerpo del mensaje
        var goCuerpo = new GameObject("CuerpoTransmision", typeof(RectTransform), typeof(TextMeshProUGUI));
        goCuerpo.transform.SetParent(panel.transform, false);
        var rtCuerpo = goCuerpo.GetComponent<RectTransform>();
        rtCuerpo.anchorMin = new Vector2(0, 0);
        rtCuerpo.anchorMax = new Vector2(1, 1);
        rtCuerpo.pivot = new Vector2(0.5f, 0.5f);
        rtCuerpo.anchoredPosition = new Vector2(0, -12);
        rtCuerpo.sizeDelta = new Vector2(700, 52);
        var tmpCuerpo = goCuerpo.GetComponent<TextMeshProUGUI>();
        tmpCuerpo.fontSize = 14;
        tmpCuerpo.color = new Color(0.85f, 0.9f, 0.85f);
        tmpCuerpo.alignment = TextAlignmentOptions.TopLeft;
        tmpCuerpo.enableWordWrapping = true;
        if (textoTiempo != null) tmpCuerpo.font = textoTiempo.font;

        textoTransmisionTitulo = tmpTit;
        textoTransmisionCuerpo = tmpCuerpo;
        bannerTransmision = panel;
        panel.SetActive(false);
    }
}