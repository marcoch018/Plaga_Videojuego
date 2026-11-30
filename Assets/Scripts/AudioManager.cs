using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sistema de audio militar integrado con sintetizador de audio procedural (Game Feel).
/// Genera clips de audio dinámicos en memoria para disparos, explosiones, impactos y fanfarrias.
/// No requiere dependencias de archivos externos y funciona de inmediato en runtime.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    [Range(0f, 1f)] public float volumenMaster = 0.85f;
    [Range(0f, 1f)] public float volumenDisparos = 0.75f;
    [Range(0f, 1f)] public float volumenExplosiones = 1.0f;
    [Range(0f, 1f)] public float volumenUI = 0.8f;

    AudioSource audioSourceFX;
    AudioSource audioSourceLoop;

    readonly Dictionary<string, AudioClip> clipsGenerados = new Dictionary<string, AudioClip>();

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
            InicializarAudioSources();
            PrecomputarSonidos();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InicializarAudioSources()
    {
        audioSourceFX = gameObject.AddComponent<AudioSource>();
        audioSourceFX.playOnAwake = false;

        audioSourceLoop = gameObject.AddComponent<AudioSource>();
        audioSourceLoop.playOnAwake = false;
        audioSourceLoop.loop = true;
    }

    void PrecomputarSonidos()
    {
        clipsGenerados["Pistola"] = GenerarSonidoDisparo(0.12f, 480f, 90f, 0.4f);
        clipsGenerados["Escopeta"] = GenerarSonidoEscopeta(0.28f);
        clipsGenerados["Rifle"] = GenerarSonidoDisparo(0.08f, 620f, 180f, 0.25f);
        clipsGenerados["Lanzallamas"] = GenerarSonidoLlamas(0.20f);
        clipsGenerados["Granada"] = GenerarSonidoExplosion(0.65f);
        clipsGenerados["Impacto"] = GenerarSonidoImpacto(0.08f);
        clipsGenerados["MuerteInsecto"] = GenerarSonidoMuerte(0.16f);
        clipsGenerados["XP"] = GenerarSonidoCampana(0.15f, 880f);
        clipsGenerados["LevelUp"] = GenerarSonidoFanfarria(0.45f);
        clipsGenerados["DanoJugador"] = GenerarSonidoGolpe(0.22f);
        clipsGenerados["Escudo"] = GenerarSonidoEscudo(0.35f);
        clipsGenerados["Alerta"] = GenerarSonidoAlerta(0.55f);
        clipsGenerados["Victoria"] = GenerarSonidoVictoria(1.1f);
        clipsGenerados["Transicion"] = GenerarSonidoTransicion(0.40f);
        clipsGenerados["RugidoReina"] = GenerarSonidoRugidoReina(0.85f);
    }

    public void PlayDisparo(int arma)
    {
        string clave = arma switch
        {
            0 => "Pistola",
            1 => "Escopeta",
            2 => "Rifle",
            3 => "Lanzallamas",
            _ => "Pistola"
        };
        ReproducirClip(clave, volumenDisparos);
    }

    public void PlayGranada() => ReproducirClip("Granada", volumenExplosiones);
    public void PlayImpacto() => ReproducirClip("Impacto", 0.5f);
    public void PlayMuerteInsecto() => ReproducirClip("MuerteInsecto", 0.7f);
    public void PlayXP() => ReproducirClip("XP", 0.65f);
    public void PlayLevelUp() => ReproducirClip("LevelUp", volumenUI);
    public void PlayDanoJugador() => ReproducirClip("DanoJugador", 0.85f);
    public void PlayEscudo() => ReproducirClip("Escudo", 0.75f);
    public void PlayAlerta() => ReproducirClip("Alerta", volumenUI);
    public void PlayVictoria() => ReproducirClip("Victoria", 1.0f);
    public void PlayTransicion() => ReproducirClip("Transicion", volumenUI);
    public void PlayRugidoReina() => ReproducirClip("RugidoReina", 1.0f);

    void ReproducirClip(string nombre, float volRelativo)
    {
        if (clipsGenerados.TryGetValue(nombre, out var clip) && clip != null && audioSourceFX != null)
        {
            audioSourceFX.PlayOneShot(clip, volRelativo * volumenMaster);
        }
    }

    // --- GENERADORES SINTÉTICOS DE FORMA DE ONDA PROCEDURAL ---

    AudioClip GenerarSonidoDisparo(float duracion, float freqInicio, float freqFin, float ruido)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = Mathf.Lerp(freqInicio, freqFin, t * t);
            float envolvente = Mathf.Pow(1f - t, 2.5f);
            float onda = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate));
            float r = (Random.value * 2f - 1f) * ruido;
            samples[i] = (onda * (1f - ruido) + r) * envolvente;
        }

        var clip = AudioClip.Create($"SFX_{freqInicio}", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoEscopeta(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float envolvente = Mathf.Pow(1f - t, 2f);
            float bass = Mathf.Sin(2f * Mathf.PI * 90f * (i / (float)sampleRate)) * Mathf.Pow(1f - t, 4f);
            float ruido = (Random.value * 2f - 1f) * 0.75f;
            samples[i] = (bass * 0.5f + ruido * 0.5f) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Escopeta", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoLlamas(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float envolvente = Mathf.Sin(t * Mathf.PI);
            float ruido = (Random.value * 2f - 1f) * 0.8f;
            samples[i] = ruido * envolvente * 0.6f;
        }

        var clip = AudioClip.Create("SFX_Llamas", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoExplosion(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float envolvente = Mathf.Pow(1f - t, 1.8f);
            float subBass = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(75f, 30f, t) * (i / (float)sampleRate));
            float rumble = (Random.value * 2f - 1f);
            samples[i] = (subBass * 0.6f + rumble * 0.4f) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Explosion", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoImpacto(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float envolvente = Mathf.Pow(1f - t, 3f);
            float onda = Mathf.Sin(2f * Mathf.PI * 220f * (i / (float)sampleRate));
            samples[i] = (onda * 0.4f + (Random.value * 2f - 1f) * 0.6f) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Impacto", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoMuerte(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = Mathf.Lerp(700f, 150f, t);
            float envolvente = Mathf.Pow(1f - t, 2f);
            float crunch = (Random.value * 2f - 1f) * 0.6f;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * 0.4f + crunch) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Muerte", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoCampana(float duracion, float freqBase)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float envolvente = Mathf.Pow(1f - t, 2.5f);
            float arm1 = Mathf.Sin(2f * Mathf.PI * freqBase * (i / (float)sampleRate));
            float arm2 = Mathf.Sin(2f * Mathf.PI * (freqBase * 1.5f) * (i / (float)sampleRate)) * 0.5f;
            samples[i] = (arm1 + arm2) * 0.5f * envolvente;
        }

        var clip = AudioClip.Create($"SFX_Campana_{freqBase}", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoFanfarria(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.50f }; // Do, Mi, Sol, Do alto
        int totalNotas = notas.Length;
        int samplesPorNota = totalSamples / totalNotas;

        for (int i = 0; i < totalSamples; i++)
        {
            int indiceNota = Mathf.Min(i / samplesPorNota, totalNotas - 1);
            float freq = notas[indiceNota];
            float tNota = (float)(i % samplesPorNota) / samplesPorNota;
            float envolvente = Mathf.Pow(1f - tNota, 1.8f);
            float onda = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate));
            samples[i] = onda * envolvente * 0.7f;
        }

        var clip = AudioClip.Create("SFX_Fanfarria", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoGolpe(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = Mathf.Lerp(120f, 45f, t);
            float envolvente = Mathf.Pow(1f - t, 2f);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Golpe", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoEscudo(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = Mathf.Sin(t * 12f) * 60f + 320f;
            float envolvente = Mathf.Sin(t * Mathf.PI);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * envolvente * 0.8f;
        }

        var clip = AudioClip.Create("SFX_Escudo", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoAlerta(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = (Mathf.Sin(t * 30f) > 0f) ? 880f : 660f;
            float envolvente = Mathf.Clamp01((1f - t) * 1.5f);
            float onda = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate));
            samples[i] = onda * envolvente * 0.7f;
        }

        var clip = AudioClip.Create("SFX_Alerta", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoVictoria(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.50f, 1318.51f }; // Do, Mi, Sol, Do alto, Mi alto
        int totalNotas = notas.Length;
        int samplesPorNota = totalSamples / totalNotas;

        for (int i = 0; i < totalSamples; i++)
        {
            int idx = Mathf.Min(i / samplesPorNota, totalNotas - 1);
            float freq = notas[idx];
            float tNota = (float)(i % samplesPorNota) / samplesPorNota;
            float env = Mathf.Pow(1f - tNota, 1.4f);
            float onda1 = Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate));
            float onda2 = Mathf.Sin(2f * Mathf.PI * (freq * 1.5f) * (i / (float)sampleRate)) * 0.35f;
            samples[i] = (onda1 + onda2) * env * 0.75f;
        }

        var clip = AudioClip.Create("SFX_Victoria", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoTransicion(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float freq = Mathf.Lerp(150f, 950f, t * t);
            float envolvente = Mathf.Sin(t * Mathf.PI);
            float ruido = (Random.value * 2f - 1f) * 0.25f;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * 0.7f + ruido) * envolvente;
        }

        var clip = AudioClip.Create("SFX_Transicion", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip GenerarSonidoRugidoReina(float duracion)
    {
        int sampleRate = 44100;
        int totalSamples = (int)(sampleRate * duracion);
        float[] samples = new float[totalSamples];

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / totalSamples;
            float pitchMod = Mathf.Sin(t * 18f) * 40f;
            float freq = Mathf.Lerp(140f, 60f, t) + pitchMod;
            float crunch = (Random.value * 2f - 1f) * 0.75f;
            float env = Mathf.Pow(1f - t, 1.3f) * Mathf.Clamp01(t * 10f);
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq * (i / (float)sampleRate)) * 0.6f + crunch * 0.4f) * env;
        }

        var clip = AudioClip.Create("SFX_RugidoReina", totalSamples, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
