using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PausaController : MonoBehaviour
{
    private const string EscenaPausa = "EscenaPausa";
    private const string EscenaInstrucciones = "EscenaInstrucciones";
    private const string EscenaSonido = "EscenaSonido";

    // Variables para controlar el estado de pausa y las escenas involucradas
    private static readonly List<EventSystem> sistemasEventoJuego =
        new List<EventSystem>();
    private static readonly Dictionary<AudioListener, bool> estadoAudioListenersJuego =
        new Dictionary<AudioListener, bool>();

    //Estado de pausa
    private static bool pausaActiva;
    //Guardar escena juego 
    private static string escenaJuegoPausada;
    //La pagina pausa o instruccion
    private static string escenaOverlayActual;

    public void PausarJuego()
    {
        //Evitar hace 2 veces de pausa
        if (pausaActiva)
            return;

        escenaJuegoPausada = SceneManager.GetActiveScene().name;
        if (escenaJuegoPausada == EscenaPausa ||
            escenaJuegoPausada == EscenaInstrucciones)
        {
            Debug.LogWarning("No se puede pausar desde una escena de pausa.");
            return;
        }

        //Si esta pausando velocidad del tiempo = 0 (normal 1)
        pausaActiva = true;
        Time.timeScale = 0f;
        GuardarYDesactivarAudioListeners(SceneManager.GetActiveScene());
        ActivarMusicaPausa();

        sistemasEventoJuego.Clear();
        foreach (EventSystem sistema in FindObjectsByType<EventSystem>())
        {
            if (!sistema.enabled)
                continue;

            sistemasEventoJuego.Add(sistema);
            sistema.enabled = false;
        }

        SFXManager.Instance.SonidoClicNormal();

        CargarOverlay(EscenaPausa);
    }

    public void ContinuarJuego()
    {
        if (!pausaActiva)
        {
            Debug.LogWarning("No hay una partida pausada para continuar.");
            return;
        }

        Scene overlay = SceneManager.GetSceneByName(escenaOverlayActual);
        if (!overlay.IsValid() || !overlay.isLoaded)
        {
            FinalizarPausa();
            return;
        }

        Scene juego = SceneManager.GetSceneByName(escenaJuegoPausada);
        if (juego.IsValid() && juego.isLoaded)
            SceneManager.SetActiveScene(juego);

        DesactivarAudioListeners(overlay);
        RestaurarMusicaJuego();
        AsyncOperation descarga = SceneManager.UnloadSceneAsync(overlay);
        if (descarga == null)
        {
            Debug.LogError("No se pudo cerrar la escena de pausa.");
            ActivarAudioListeners(overlay);
            return;
        }

        descarga.completed += _ => FinalizarPausa();
    }

    public void ReiniciarJuego()
    {
        string escena = pausaActiva
            ? escenaJuegoPausada
            : SceneManager.GetActiveScene().name;

        LimpiarEstadoPausa();
        Time.timeScale = 1f;
        SFXManager.Instance.SonidoClicNormal();
        SceneManager.LoadScene(escena);
    }

    public void AlInstruccion()
    {
        if (pausaActiva)
            CambiarOverlay(EscenaInstrucciones);
        else
            SceneManager.LoadScene(EscenaInstrucciones);
    }
    public void AlSonido()
    {
        if (pausaActiva)
            CambiarOverlay(EscenaSonido);
        else
            SceneManager.LoadScene(EscenaSonido);
    }

    public void AlSigienteNivel()
    {
        LimpiarEstadoPausa();
        Time.timeScale = 1f;
        SceneManager.LoadScene("SigienteNivel");
    }

    public void AlPausa()
    {
        if (pausaActiva)
            CambiarOverlay(EscenaPausa);
        else
            SceneManager.LoadScene(EscenaPausa);
    }

    public void AlMenu()
    {
        LimpiarEstadoPausa();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }


    private static void CambiarOverlay(string nombreEscena)
    {
        Scene overlayAnterior =
            SceneManager.GetSceneByName(escenaOverlayActual);

        if (!overlayAnterior.IsValid() || !overlayAnterior.isLoaded)
        {
            CargarOverlay(nombreEscena);
            return;
        }

        DesactivarAudioListeners(overlayAnterior);

        // Primero cargar la nueva pantalla
        AsyncOperation carga =
            SceneManager.LoadSceneAsync(nombreEscena, LoadSceneMode.Additive);

        if (carga == null)
        {
            Debug.LogError("No se pudo cargar la nueva pantalla.");
            ActivarAudioListeners(overlayAnterior);
            return;
        }

        carga.completed += _ =>
        {
            Scene nuevoOverlay =
                SceneManager.GetSceneByName(nombreEscena);

            if (!nuevoOverlay.IsValid() || !nuevoOverlay.isLoaded)
            {
                Debug.LogError("La nueva pantalla no se cargó correctamente.");
                ActivarAudioListeners(overlayAnterior);
                return;
            }

            ActivarAudioListeners(nuevoOverlay);
            escenaOverlayActual = nombreEscena;
            SceneManager.SetActiveScene(nuevoOverlay);

            // Descargar la pantalla anterior
            AsyncOperation descarga =
                SceneManager.UnloadSceneAsync(overlayAnterior);

            if (descarga == null)
            {
                Debug.LogError("No se pudo cerrar la pantalla anterior.");
                return;
            }
        };
    }

    private static void CargarOverlay(string nombreEscena)
    {
        AsyncOperation carga =
            SceneManager.LoadSceneAsync(nombreEscena, LoadSceneMode.Additive);
        if (carga == null)
        {
            Debug.LogError("No se pudo cargar la pantalla: " + nombreEscena);
            FinalizarPausa();
            return;
        }

        carga.completed += _ =>
        {
            Scene overlay = SceneManager.GetSceneByName(nombreEscena);
            if (!overlay.IsValid() || !overlay.isLoaded)
            {
                Debug.LogError("La pantalla no se cargó correctamente: " + nombreEscena);
                FinalizarPausa();
                return;
            }

            escenaOverlayActual = nombreEscena;
            ActivarAudioListeners(overlay);
            SceneManager.SetActiveScene(overlay);
        };
    }


    private static void FinalizarPausa()
    {
        Scene overlay = SceneManager.GetSceneByName(escenaOverlayActual);
        if (overlay.IsValid() && overlay.isLoaded)
            DesactivarAudioListeners(overlay);

        Scene juego = SceneManager.GetSceneByName(escenaJuegoPausada);
        if (juego.IsValid() && juego.isLoaded)
            SceneManager.SetActiveScene(juego);

        RestaurarAudioListenersJuego();

        foreach (EventSystem sistema in sistemasEventoJuego)
        {
            if (sistema != null)
                sistema.enabled = true;
        }

        sistemasEventoJuego.Clear();
        LimpiarEstadoPausa();
        Time.timeScale = 1f;
    }

    private static void LimpiarEstadoPausa()
    {
        Scene overlay = SceneManager.GetSceneByName(escenaOverlayActual);
        if (overlay.IsValid() && overlay.isLoaded)
            DesactivarAudioListeners(overlay);

        pausaActiva = false;
        escenaJuegoPausada = null;
        escenaOverlayActual = null;
        sistemasEventoJuego.Clear();
        estadoAudioListenersJuego.Clear();
    }

    private static void GuardarYDesactivarAudioListeners(Scene escena)
    {
        estadoAudioListenersJuego.Clear();
        foreach (AudioListener listener in ObtenerAudioListeners(escena))
        {
            estadoAudioListenersJuego.Add(listener, listener.enabled);
            listener.enabled = false;
        }
    }

    private static void RestaurarAudioListenersJuego()
    {
        foreach (KeyValuePair<AudioListener, bool> estado in estadoAudioListenersJuego)
        {
            if (estado.Key != null)
                estado.Key.enabled = estado.Value;
        }

        estadoAudioListenersJuego.Clear();
    }

    private static void ActivarAudioListeners(Scene escena)
    {
        foreach (AudioListener listener in ObtenerAudioListeners(escena))
            listener.enabled = true;
    }

    private static void DesactivarAudioListeners(Scene escena)
    {
        foreach (AudioListener listener in ObtenerAudioListeners(escena))
            listener.enabled = false;
    }

    private static void ActivarMusicaPausa()
    {
        if (BGManager.Instance != null)
            BGManager.Instance.ActivarMusicaPausa();
    }

    private static void RestaurarMusicaJuego()
    {
        if (BGManager.Instance != null)
            BGManager.Instance.RestaurarMusicaJuego();
    }

    private static List<AudioListener> ObtenerAudioListeners(Scene escena)
    {
        List<AudioListener> listeners = new List<AudioListener>();
        if (!escena.IsValid() || !escena.isLoaded)
            return listeners;

        foreach (GameObject objeto in escena.GetRootGameObjects())
            listeners.AddRange(objeto.GetComponentsInChildren<AudioListener>(true));

        return listeners;
    }

    public static void ActivarBGM()
    {
        SonidoClic();
        if (BGManager.Instance != null && BGManager.Instance.musica != null)
            BGManager.Instance.musica.mute = false;
    }

    public static void DesactivarBGM()
    {
        SonidoClic();
        if (BGManager.Instance != null && BGManager.Instance.musica != null)
            BGManager.Instance.musica.mute = true;
    }

    public static void ActivarSFX()
    {
        SonidoClic();
        if (SFXManager.Instance != null && SFXManager.Instance.sonido != null)
            SFXManager.Instance.sonido.mute = false;
    }

    public static void DesactivarSFX()
    {
        SonidoClic();
        if (SFXManager.Instance != null && SFXManager.Instance.sonido != null)
            SFXManager.Instance.sonido.mute = true;
    }

    public static void SonidoClic()
    {
        SFXManager.Instance.SonidoClicNormal();
    }
    public static void SonidoAAA()
    {
        SFXManager.Instance.SonidoColision();
    }
}
