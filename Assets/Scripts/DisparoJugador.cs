using System.Collections;
using UnityEngine;

public class DisparoJugador : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject prefabProyectil;
    public GameObject prefabArea;

    [Header("Referencias")]
    public Transform armaHolder;
    public SpriteRenderer srArma;
    public SpriteRenderer srJugador;

    [Header("Sprites (orden: pistola, escopeta, rifle, lanzallamas)")]
    public Sprite[] sprites;
    public string[] nombres = { "PISTOLA", "ESCOPETA", "RIFLE", "LANZALLAMAS" };

    [Header("Cadencia / daño por arma")]
    public float[] cadencias   = { 0.18f, 0.65f, 0.10f, 0.08f };
    public float[] danos       = { 40f,   18f,   22f,   12f   };
    public float[] velocidades = { 18f,   15f,   24f,   12f   };
    public float[] vidas       = { 2.5f,  1.2f,  2.5f,  0.5f  };

    [Header("Disparo")]
    public int[] proyectilesPorDisparo = { 1, 8, 1, 1 };
    public float[] dispersiones        = { 0f, 35f, 3.5f, 0f };
    public int[] balasPorRafaga        = { 1, 1, 1, 1 };
    public float intervaloRafaga = 0.05f;

    [Header("Capacidad de Munición")]
    public int[] capacidades          = { 18, 8, 40, 80 };
    public float[] tiemposRecarga      = { 0.5f, 0.8f, 0.9f, 1.0f };

    [Header("Offset del cañón respecto al pivote (por arma)")]
    public float[] offsetCanon = { 0.45f, 0.85f, 1.10f, 0.95f };

    [Header("Volteo del arma")]
    public float offsetManoDerecha   = 1.5f;
    public float offsetManoIzquierda = -1.5f;
    public float offsetY = 5.5f;

    [Header("Retroceso visual (Game Feel)")]
    public float[] retrocesosPorArma = { 0.20f, 0.45f, 0.12f, 0.04f };

    [Header("Modificadores de Mejoras (HU-09)")]
    public float multiplicadorDano = 1f;
    public float multiplicadorCadencia = 1f;
    public float multiplicadorAlcance = 1f;

    int armaActiva;
    float proximoDisparo;
    int municion;
    bool recargando;
    float tiempoFinRecarga;
    float retrocesoActual;

    int CapacidadActual => (capacidades != null && armaActiva < capacidades.Length) ? capacidades[armaActiva] : 30;
    float TiempoRecargaActual => (tiemposRecarga != null && armaActiva < tiemposRecarga.Length) ? tiemposRecarga[armaActiva] : 0.8f;

    void Awake()
    {
        // Auto-asignación de referencias si no fueron asignadas en el Inspector o Prefab
        if (armaHolder == null)
        {
            armaHolder = transform.Find("ArmaHolder");
            if (armaHolder == null)
            {
                foreach (Transform child in transform)
                {
                    if (child.name.ToLower().Contains("arma"))
                    {
                        armaHolder = child;
                        break;
                    }
                }
            }
        }

        if (srJugador == null)
        {
            srJugador = GetComponent<SpriteRenderer>();
        }

        if (srArma == null && armaHolder != null)
        {
            srArma = armaHolder.GetComponentInChildren<SpriteRenderer>();
        }

        // Asegurar que el rifle sea continuo sin ráfagas
        if (balasPorRafaga != null && balasPorRafaga.Length > 2)
        {
            balasPorRafaga[2] = 1;
        }
    }

    void Start() => Equipar(0);

    void Update()
    {
        // Si armaHolder sigue sin asignarse, intentar recuperarlo o salir para evitar excepción
        if (armaHolder == null)
        {
            armaHolder = transform.Find("ArmaHolder");
            if (armaHolder == null) return;
        }

        // Cambio de arma
        if (Input.GetKeyDown(KeyCode.Alpha1)) Equipar(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Equipar(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Equipar(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Equipar(3);

        // Recarga manual
        if (Input.GetKeyDown(KeyCode.R) && !recargando && municion < CapacidadActual)
        {
            IniciarRecarga();
        }

        // Gestión de recarga
        if (recargando)
        {
            if (Time.time >= tiempoFinRecarga)
            {
                municion = CapacidadActual;
                recargando = false;
                HUDManager.Instancia?.SetMunicion(municion, CapacidadActual);
            }
        }

        // Apuntado y orientación
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 raton = cam.ScreenToWorldPoint(Input.mousePosition);
        raton.z = 0f;
        Vector2 dir = (raton - armaHolder.position).normalized;
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bool mirandoIzquierda = dir.x < 0f;

        armaHolder.rotation = Quaternion.Euler(0f, 0f, angulo);
        if (srArma != null) srArma.flipY = mirandoIzquierda;

        if (srJugador != null) srJugador.flipX = mirandoIzquierda;

        // Recuperación suave del retroceso
        retrocesoActual = Mathf.MoveTowards(retrocesoActual, 0f, Time.deltaTime * 3.5f);

        Vector3 pos = armaHolder.localPosition;
        float posXBase = mirandoIzquierda ? offsetManoIzquierda : offsetManoDerecha;
        pos.x = posXBase - (dir.x * retrocesoActual);
        pos.y = offsetY - (dir.y * retrocesoActual);
        armaHolder.localPosition = pos;

        // Lógica de disparo diferenciada:
        // Pistola: únicamente clic individual (GetButtonDown)
        // Rifle, Escopeta y Lanzallamas: clic mantenido continuo (GetButton)
        bool quiereDisparar = (armaActiva == 0)
            ? Input.GetButtonDown("Fire1")
            : Input.GetButton("Fire1");

        if (quiereDisparar && Time.time >= proximoDisparo && !recargando)
        {
            if (municion > 0)
            {
                Disparar();
                municion--;
                HUDManager.Instancia?.SetMunicion(municion, CapacidadActual);

                // Aplicar retroceso visual
                if (retrocesosPorArma != null && armaActiva < retrocesosPorArma.Length)
                {
                    retrocesoActual = retrocesosPorArma[armaActiva];
                }

                float cadenciaEfectiva = cadencias[armaActiva] / Mathf.Max(0.1f, multiplicadorCadencia);
                proximoDisparo = Time.time + cadenciaEfectiva;

                // Al agotar la última bala, iniciar recarga inmediata
                if (municion <= 0)
                {
                    IniciarRecarga();
                }
            }
            else
            {
                IniciarRecarga();
            }
        }
    }

    void IniciarRecarga()
    {
        if (recargando) return;
        recargando = true;
        tiempoFinRecarga = Time.time + TiempoRecargaActual;
    }

    void Equipar(int i)
    {
        armaActiva = i;
        recargando = false;
        if (srArma == null && armaHolder != null)
        {
            srArma = armaHolder.GetComponentInChildren<SpriteRenderer>();
        }
        if (sprites != null && i < sprites.Length && srArma != null) srArma.sprite = sprites[i];

        municion = CapacidadActual;
        HUDManager.Instancia?.SetArma(nombres[i]);
        if (sprites != null && i < sprites.Length) HUDManager.Instancia?.SetIconoArma(sprites[i]);
        HUDManager.Instancia?.SetMunicion(municion, CapacidadActual);
        HUDManager.Instancia?.SetArmaActiva(i);
    }

    void Disparar()
    {
        AudioManager.Instancia?.PlayDisparo(armaActiva);
        if (armaActiva == 1) ScreenShake.Instancia?.Sacudir(0.18f);

        if (armaActiva == 3) { DispararArea(); return; }
        if (proyectilesPorDisparo[armaActiva] > 1) { DispararEscopeta(); return; }
        if (balasPorRafaga[armaActiva] > 1) { StartCoroutine(Rafaga()); return; }

        // Rifle o Pistola: si tiene dispersión (ej. rifle automático), aplicarla ligeramente
        Vector2 dir = DireccionRaton();
        if (dispersiones != null && dispersiones[armaActiva] > 0.01f)
        {
            float anguloDispersion = Random.Range(-dispersiones[armaActiva], dispersiones[armaActiva]) * 0.5f;
            dir = Quaternion.Euler(0, 0, anguloDispersion) * dir;
        }

        DispararUno(dir);
    }

    IEnumerator Rafaga()
    {
        int n = balasPorRafaga[armaActiva];
        for (int i = 0; i < n; i++)
        {
            DispararUno(DireccionRaton());
            yield return new WaitForSeconds(intervaloRafaga);
        }
    }

    void DispararEscopeta()
    {
        Vector2 baseDir = DireccionRaton();
        float baseAng = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
        float mitad = dispersiones[armaActiva] * 0.5f;
        int n = proyectilesPorDisparo[armaActiva];

        for (int i = 0; i < n; i++)
        {
            float t = n == 1 ? 0.5f : (float)i / (n - 1);
            float ang = baseAng + Mathf.Lerp(-mitad, mitad, t) + Random.Range(-1.5f, 1.5f);
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            DispararUno(dir, Random.Range(0.92f, 1.10f));
        }
    }

    void DispararUno(Vector2 dir, float factorVelocidad = 1f)
    {
        if (prefabProyectil == null) return;
        Vector3 pos = ObtenerBocaCanon();
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        var go = Instantiate(prefabProyectil, pos, Quaternion.Euler(0f, 0f, angulo));
        var p = go.GetComponent<Proyectil>();
        if (p != null)
        {
            p.dano = danos[armaActiva] * multiplicadorDano;
            p.velocidad = velocidades[armaActiva] * factorVelocidad;
            p.tiempoVida = vidas[armaActiva] * multiplicadorAlcance;
        }
    }

    void DispararArea()
    {
        if (prefabArea == null) return;
        Vector2 dir = DireccionRaton();
        Vector2 centro = (Vector2)ObtenerBocaCanon() + dir * 1.1f;
        var areaGO = Instantiate(prefabArea, centro, Quaternion.identity);
        var a = areaGO.GetComponent<AreaDano>();
        if (a != null) a.Configurar(danos[armaActiva] * multiplicadorDano, 0.05f, 0.16f, 2.2f);
    }

    Vector3 ObtenerBocaCanon()
    {
        if (armaHolder == null) return transform.position;
        return armaHolder.position + armaHolder.right * offsetCanon[armaActiva];
    }

    Vector2 DireccionRaton()
    {
        if (armaHolder == null) return transform.right;
        Camera cam = Camera.main;
        Vector3 raton = cam != null ? cam.ScreenToWorldPoint(Input.mousePosition) : Vector3.zero;
        raton.z = 0f;
        return ((Vector2)(raton - armaHolder.position)).normalized;
    }
}
