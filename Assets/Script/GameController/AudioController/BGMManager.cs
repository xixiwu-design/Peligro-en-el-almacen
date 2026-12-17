using UnityEngine;
using UnityEngine.SceneManagement;

public class BGManager : MonoBehaviour
{
    public static BGManager Instance;

    [Header("Musica")]
    public AudioSource musica;

    [Header("BGM")]
    public AudioClip MenuBGM;
    public AudioClip Juego1BGM;
    public AudioClip Juego2BGM;
    public AudioClip PausaBGM;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += CambiarMusica;
        musica.ignoreListenerPause = true;
    }

    private void Start()
    {
        CambiarMusica(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void CambiarMusica(Scene escena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Additive)
            return;

        AudioClip nuevaMusica = null;

        if (escena.name == "Menu" ||
            escena.name == "Inicio" ||
            escena.name == "HistoriajugadorUno" ||
            escena.name == "HistoriajugadorDos"||
            escena.name == "Ganado")
            nuevaMusica = MenuBGM;

        else if (escena.name == "1Jugadores 1" ||
                 escena.name == "1Jugadores 2" ||
                 escena.name == "1Jugadores 3" ||
                 escena.name == "1Jugadores 4" ||
                 escena.name == "1Jugadores 5")
            nuevaMusica = Juego1BGM;

        else if (escena.name == "2Jugadores 1" ||
                 escena.name == "2Jugadores 2" ||
                 escena.name == "2Jugadores 3" ||
                 escena.name == "2Jugadores 4" ||
                 escena.name == "2Jugadores 5")
            nuevaMusica = Juego2BGM;

        else if (escena.name == "SigienteNivel" ||
                 escena.name == "Fallado")
        {
            if (GameManager.Instance == null)
                Debug.LogWarning("No se pudo determinar el modo de juego para la escena: " + escena.name);
            else
                nuevaMusica = GameManager.Instance.DosJugadores ? Juego2BGM : Juego1BGM;
        }

        else if (escena.name == "EscenaPausa"||
                 escena.name == "EscenaInstrucciones"||
                 escena.name == "EscenaSonido")
            nuevaMusica = PausaBGM;

        if (musica.clip == nuevaMusica)
            return;

        CambiarMusicaDirectamente(nuevaMusica);
    }

    public void ActivarMusicaPausa()
    {
        CambiarMusicaDirectamente(PausaBGM);
    }

    public void RestaurarMusicaJuego()
    {
        CambiarMusica(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void CambiarMusicaDirectamente(AudioClip nuevaMusica)
    {
        if (musica.clip == nuevaMusica)
            return;

        musica.clip = nuevaMusica;

        if (nuevaMusica != null)
        {
            musica.loop = true;
            musica.Play();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= CambiarMusica;
    }
}
