using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Garantiza un estado limpio cada vez que se carga o reinicia una escena:
/// - Restaura Time.timeScale = 1f y AudioListener.pause = false.
/// - Resetea GameManager.juegoTerminado = false.
/// - Asegura que todos los PuntoDeSpawn y JefeReina estén activos al reiniciar.
/// </summary>
public class EstabilizadorReinicio : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegistrarHookEscena()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.juegoTerminado = false;
        }

        // Reactivar spawners por si quedaron deshabilitados al derrotar a La Reina
        foreach (var spawner in Object.FindObjectsOfType<PuntoDeSpawn>(true))
        {
            if (spawner != null && spawner.gameObject.activeInHierarchy)
            {
                spawner.enabled = true;
            }
        }

        // Asegurar que JefeReina esté activo si existe en la escena
        foreach (var jefe in Object.FindObjectsOfType<JefeReina>(true))
        {
            if (jefe != null)
            {
                jefe.gameObject.SetActive(true);
                jefe.enabled = true;
            }
        }
    }
}