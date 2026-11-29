using UnityEngine;

/// <summary>
/// Animación por frames sin Animator Controller. Arrastra los sprites ya cortados
/// de tu spritesheet (araña_0, araña_1...) a cada clip en el Inspector.
/// Uso: animador.Reproducir("Caminar"); animador.Reproducir("Muerte");
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimador : MonoBehaviour
{
    [System.Serializable]
    public class Clip
    {
        public string nombre = "Caminar";
        public Sprite[] frames;
        public float fps = 10f;
        public bool loop = true;
    }

    public Clip[] clips;
    public string clipInicial = "Caminar";
    [Tooltip("Desfase aleatorio para que un grupo no aletee/camine sincronizado.")]
    public bool frameInicialAleatorio = true;

    SpriteRenderer sr;
    Clip actual;
    float tiempo;
    int indice;

    public bool Terminado { get; private set; }
    public string ClipActual => actual != null ? actual.nombre : "";

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        Reproducir(clipInicial, true);
        if (frameInicialAleatorio && actual != null && actual.frames != null && actual.frames.Length > 0)
        {
            indice = Random.Range(0, actual.frames.Length);
            sr.sprite = actual.frames[indice];
        }
    }

    public void Reproducir(string nombre, bool reiniciar = false)
    {
        if (!reiniciar && actual != null && actual.nombre == nombre) return;
        foreach (var c in clips)
        {
            if (c.nombre != nombre || c.frames == null || c.frames.Length == 0) continue;
            actual = c;
            indice = 0;
            tiempo = 0f;
            Terminado = false;
            sr.sprite = c.frames[0];
            return;
        }
    }

    void Update()
    {
        if (actual == null || Terminado || actual.fps <= 0f) return;

        tiempo += Time.deltaTime;
        float dur = 1f / actual.fps;
        while (tiempo >= dur)
        {
            tiempo -= dur;
            indice++;
            if (indice >= actual.frames.Length)
            {
                if (actual.loop) indice = 0;
                else { indice = actual.frames.Length - 1; Terminado = true; break; }
            }
        }
        sr.sprite = actual.frames[indice];
    }
}
